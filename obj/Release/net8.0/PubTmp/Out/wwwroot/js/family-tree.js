

function initTree(members) {
    // البيانات من السيرفر
    console.log(members);
    var nodesData = members.map(m => ({
        id: m.Id,
        pid: m.ParentId,
        Name: m.Name,
        BirthYear: m.BirthYear ?? "غير معروف",
        DeathYear: m.DeathYear ?? "",
        IsDead: m.IsDead,
        nationalIdCard: m.nationalIdCard ?? "غير متوفر",
        phone: m.phone ?? "غير متوفر",
        gender: m.gender,
        img: m.ImageUrl && m.ImageUrl.trim() !== "" ?   `${window.location.origin}${m.ImageUrl}`
            : `${window.location.origin}/images/default.png`,
        IsVIP: m.IsVIP
    }));



    // تحديد المتوفيين
    const deadIds = members.filter(m => m.IsDead).map(m => m.Id);
    // تحديد VIP
    const VipIDs = members.filter(m => m.IsVIP && !m.IsDead).map(m => m.Id);

    // تخصيص قالب olivia كامل مع صورة واسم وسنة الميلاد
    OrgChart.templates.olivia = Object.assign({}, OrgChart.templates.base);

    // خلفية العقدة
    OrgChart.templates.olivia.node =
        '<rect x="0" y="0" height="130" width="250" rx="20" ry="20" fill="#e8f5e9" stroke-width="2" stroke="#4caf50"></rect>';

    // صورة العضو - دائرة مقطوعة
    OrgChart.templates.olivia.img_0 =
        '<clipPath id="{randId}"><circle cx="70" cy="65" r="50"></circle></clipPath>' +
        '<image preserveAspectRatio="xMidYMid slice" clip-path="url(#{randId})" x="20" y="15" width="100" height="100" xlink:href="{val}"></image>';

    // اسم العضو
    OrgChart.templates.olivia.field_0 =
        '<text data-width="120" class="olivia-f0" x="140" y="55" style="font-weight:bold; font-size:18px; fill:#2e7d32;">{val}</text>';

    // سنة الميلاد
    OrgChart.templates.olivia.field_1 =
        '<text data-width="120" class="olivia-f1" x="140" y="80" style="font-size:14px; fill:#66bb6a;">{val}</text>';

    // رسم الشجرة
    var chart = new OrgChart(document.getElementById("tree"), {
        template: "olivia",
        layout: OrgChart.tree,
        orientation: OrgChart.orientation.top,
        nodeBinding: {
            field_0: "Name",
            field_1: "BirthYear",
            img_0: "img"
        },
        nodes: nodesData,
        exportUrl: "https://balkangraph.com/export",
        editForm: {
            buttons: {
                edit: null,
                remove: null,
                share: null,
                pdf: null
            }
        },
        nodeMenu: {
            addChild: {
                text: " إضافة ابن / ابنة",
                icon: OrgChart.icon.add(24, 24, '#28a745'),
                onClick: function (nodeId) {
                    window.location.href = '/Family/AddPerson/' + nodeId;
                }
            },
            edit: {
                text: " تعديل",
                icon: OrgChart.icon.edit(24, 24, '#007bff'),
                onClick: function (nodeId) {
                    window.location.href = '/Family/EditMember/' + nodeId;
                }
            },
            delete: {
                text: " حذف",
                icon: OrgChart.icon.remove(24, 24, '#FF0000'),
                onClick: function (nodeId) {
                    if (confirm("هل أنت متأكد أنك تريد حذف هذا الفرد؟")) {
                        document.getElementById("deleteId").value = nodeId;
                        document.getElementById("deleteForm").submit();
                    }
                }
            },
            makeVIP: {
                text: "⭐ VIP",
                onClick: function (nodeId) {
                    if (confirm("هل أنت متأكد أنك تريد تغيير حالة VIP لهذا الفرد؟")) {
                        document.getElementById("vipId").value = nodeId;
                        document.getElementById("vipForm").submit();
                    }
                }
            }
        },
        menu: {
            pdf: { text: "تصدير PDF" },
            png: { text: "تصدير PNG" }
        }
    });

    // إضافة شريط أسود للمتوفيين
    chart.on("render", function () {
        setTimeout(() => {
            deadIds.forEach(id => {
                const node = document.querySelector(`g[data-n-id='${id}']`);
                if (node) {
                    const ribbon = document.createElementNS("http://www.w3.org/2000/svg", "rect");
                    ribbon.setAttribute("x", "200");
                    ribbon.setAttribute("y", "0");
                    ribbon.setAttribute("width", "30");
                    ribbon.setAttribute("height", "30");
                    ribbon.setAttribute("rx", "10");
                    ribbon.setAttribute("ry", "10");
                    ribbon.setAttribute("fill", "rgba(0,0,0,0.9)");
                    ribbon.setAttribute("transform", "rotate(90 225 25)");
                    ribbon.setAttribute("class", "dead-corner");
                    node.appendChild(ribbon);
                }
            });

            VipIDs.forEach(id => {
                const node = document.querySelector(`g[data-n-id='${id}']`);
                if (node) {
                    const star = document.createElementNS("http://www.w3.org/2000/svg", "text");
                    star.setAttribute("x", "225");
                    star.setAttribute("y", "25");
                    star.setAttribute("font-size", "24");
                    star.setAttribute("fill", "gold");
                    star.setAttribute("text-anchor", "middle");
                    star.classList.add("vip-star");
                    star.textContent = "★";
                    node.appendChild(star);
                }
            });
        }, 100);
    });
}
