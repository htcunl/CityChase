# -*- coding: utf-8 -*-
from pathlib import Path

from reportlab.graphics.shapes import Circle, Drawing, Line, Polygon, Rect, String
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import cm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.platypus import PageBreak, Paragraph, SimpleDocTemplate, Spacer, Table, TableStyle


PROJECT_DIR = Path(r"C:\unityhub\My project (8)")
OUTPUT_PATH = PROJECT_DIR / "CityChase_Proje_Raporu.pdf"

AUTHOR_NAME = "Hatice Ünal"
STUDENT_NUMBER = "222511040"
REPORT_DATE = "19 Mayıs 2026"
PROJECT_PATH = r"C:\unityhub\My project (8)"
SCENE_PATH = r"Assets/Scenes/SampleScene.unity"


def register_fonts() -> None:
    pdfmetrics.registerFont(TTFont("ArialTR", r"C:\Windows\Fonts\arial.ttf"))
    pdfmetrics.registerFont(TTFont("ArialTR-Bold", r"C:\Windows\Fonts\arialbd.ttf"))


def build_styles():
    styles = getSampleStyleSheet()
    styles.add(
        ParagraphStyle(
            name="BodyTR",
            parent=styles["BodyText"],
            fontName="ArialTR",
            fontSize=10.4,
            leading=15,
            textColor=colors.HexColor("#243241"),
            alignment=TA_JUSTIFY,
            spaceAfter=6,
        )
    )
    styles.add(
        ParagraphStyle(
            name="CoverTitle",
            parent=styles["Title"],
            fontName="ArialTR-Bold",
            fontSize=25,
            leading=31,
            alignment=TA_CENTER,
            textColor=colors.white,
            spaceAfter=8,
        )
    )
    styles.add(
        ParagraphStyle(
            name="CoverSubtitle",
            parent=styles["BodyTR"],
            fontName="ArialTR",
            fontSize=12,
            leading=18,
            alignment=TA_CENTER,
            textColor=colors.HexColor("#dbeafe"),
        )
    )
    styles.add(
        ParagraphStyle(
            name="MetaTR",
            parent=styles["BodyTR"],
            fontName="ArialTR",
            fontSize=10,
            leading=14,
            alignment=TA_CENTER,
            textColor=colors.HexColor("#cbd5e1"),
        )
    )
    styles.add(
        ParagraphStyle(
            name="SectionTR",
            parent=styles["Heading1"],
            fontName="ArialTR-Bold",
            fontSize=16,
            leading=21,
            textColor=colors.HexColor("#0f172a"),
            spaceBefore=10,
            spaceAfter=8,
        )
    )
    styles.add(
        ParagraphStyle(
            name="SubSectionTR",
            parent=styles["Heading2"],
            fontName="ArialTR-Bold",
            fontSize=12.4,
            leading=17,
            textColor=colors.HexColor("#1d4ed8"),
            spaceBefore=8,
            spaceAfter=5,
        )
    )
    styles.add(
        ParagraphStyle(
            name="BulletTR",
            parent=styles["BodyTR"],
            leftIndent=14,
            bulletIndent=3,
            firstLineIndent=0,
            spaceAfter=4,
        )
    )
    styles.add(
        ParagraphStyle(
            name="CardTitle",
            parent=styles["BodyTR"],
            fontName="ArialTR-Bold",
            fontSize=11.2,
            leading=15,
            textColor=colors.HexColor("#0f172a"),
            alignment=TA_CENTER,
            spaceAfter=3,
        )
    )
    return styles


def para(text: str, styles, style: str = "BodyTR") -> Paragraph:
    return Paragraph(text.replace("\n", "<br/>"), styles[style])


def bullet(text: str, styles) -> Paragraph:
    return Paragraph(text, styles["BulletTR"], bulletText="•")


def card(title: str, body: str, styles) -> Table:
    table = Table([[para(title, styles, "CardTitle")], [para(body, styles)]], colWidths=[7.75 * cm])
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, -1), colors.HexColor("#eff6ff")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#bfdbfe")),
                ("LEFTPADDING", (0, 0), (-1, -1), 10),
                ("RIGHTPADDING", (0, 0), (-1, -1), 10),
                ("TOPPADDING", (0, 0), (-1, -1), 10),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 10),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    return table


def cover_table(styles) -> Table:
    rows = [
        [para("City Chase Proje Raporu", styles, "CoverTitle")],
        [para("Projenin amacı, oynanış yapısı, teknik mimarisi ve Unity kullanım bileşenlerini açıklayan kapsamlı rapor", styles, "CoverSubtitle")],
        [
            para(
                f"Hazırlayan: {AUTHOR_NAME}<br/>"
                f"Öğrenci No: {STUDENT_NUMBER}<br/>"
                f"Tarih: {REPORT_DATE}<br/>"
                f"Proje Dizini: {PROJECT_PATH}<br/>"
                f"Ana Sahne: {SCENE_PATH}",
                styles,
                "MetaTR",
            )
        ],
    ]
    table = Table(rows, colWidths=[16.3 * cm])
    table.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, -1), colors.HexColor("#0f172a")),
                ("LEFTPADDING", (0, 0), (-1, -1), 18),
                ("RIGHTPADDING", (0, 0), (-1, -1), 18),
                ("TOPPADDING", (0, 0), (-1, -1), 20),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 20),
            ]
        )
    )
    return table


def project_summary_drawing() -> Drawing:
    drawing = Drawing(17 * cm, 4.8 * cm)
    drawing.add(String(10, 120, "Proje Özeti", fontName="ArialTR-Bold", fontSize=13, fillColor=colors.HexColor("#0f172a")))

    items = [
        ("Oyun Türü", "Şehir içi araba kovalamaca oyunu", "#dbeafe", "#1d4ed8"),
        ("Ana Hedef", "Bankaya git, polisten kaç, puan topla", "#dcfce7", "#166534"),
        ("Temel Mekanik", "Sürüş, toplama, ateş etme, takip", "#fef3c7", "#92400e"),
        ("Teknik Yapı", "Runtime sahne üretimi ve AI sistemleri", "#fee2e2", "#b91c1c"),
    ]

    x = 10
    for title, value, fill, accent in items:
        drawing.add(Rect(x, 22, 104, 72, rx=10, ry=10, fillColor=colors.HexColor(fill), strokeColor=colors.HexColor(accent), strokeWidth=0.8))
        drawing.add(Circle(x + 14, 74, 5, fillColor=colors.HexColor(accent), strokeColor=colors.HexColor(accent)))
        drawing.add(String(x + 52, 74, title, textAnchor="middle", fontName="ArialTR-Bold", fontSize=9.1, fillColor=colors.HexColor("#0f172a")))
        drawing.add(String(x + 52, 48, value, textAnchor="middle", fontName="ArialTR", fontSize=7.5, fillColor=colors.HexColor("#334155")))
        x += 114
    return drawing


def gameplay_flow_drawing() -> Drawing:
    drawing = Drawing(17 * cm, 6.8 * cm)
    drawing.add(String(240, 175, "Oynanış Döngüsü", textAnchor="middle", fontName="ArialTR-Bold", fontSize=13, fillColor=colors.HexColor("#0f172a")))

    steps = [
        (10, 78, 100, 54, "#dbeafe", "1. Başlangıç", "Oyuncu araçla\nşehirde doğar"),
        (125, 78, 100, 54, "#dcfce7", "2. Hareket", "Ok tuşları ile\nsürüş"),
        (240, 78, 100, 54, "#fef3c7", "3. Etkileşim", "Altın topla,\ntrafikten kaç"),
        (355, 78, 100, 54, "#fee2e2", "4. Hedef", "Bankaya yönel ve\npolisle mücadele et"),
    ]

    for x, y, w, h, fill, title, subtitle in steps:
        drawing.add(Rect(x, y, w, h, rx=10, ry=10, fillColor=colors.HexColor(fill), strokeColor=colors.HexColor("#334155"), strokeWidth=0.8))
        drawing.add(String(x + w / 2, y + h - 16, title, textAnchor="middle", fontName="ArialTR-Bold", fontSize=9.5, fillColor=colors.HexColor("#0f172a")))
        subtitle_lines = subtitle.split("\n")
        for index, line in enumerate(subtitle_lines):
            drawing.add(
                String(
                    x + w / 2,
                    y + h - 34 - (index * 10),
                    line,
                    textAnchor="middle",
                    fontName="ArialTR",
                    fontSize=7.7,
                    fillColor=colors.HexColor("#334155"),
                )
            )

    def arrow(x1, y1, x2, y2):
        drawing.add(Line(x1, y1, x2, y2, strokeColor=colors.HexColor("#2563eb"), strokeWidth=2))
        drawing.add(Polygon([x2, y2, x2 - 6, y2 + 3, x2 - 6, y2 - 3], fillColor=colors.HexColor("#2563eb"), strokeColor=colors.HexColor("#2563eb")))

    arrow(110, 105, 125, 105)
    arrow(225, 105, 240, 105)
    arrow(340, 105, 355, 105)
    return drawing


def architecture_drawing() -> Drawing:
    drawing = Drawing(17 * cm, 9.4 * cm)

    def box(x, y, w, h, fill, title, subtitle):
        drawing.add(Rect(x, y, w, h, rx=10, ry=10, fillColor=fill, strokeColor=colors.HexColor("#1e293b"), strokeWidth=1))
        drawing.add(String(x + w / 2, y + h - 16, title, textAnchor="middle", fontName="ArialTR-Bold", fontSize=10.4, fillColor=colors.HexColor("#0f172a")))
        subtitle_lines = subtitle.split("\n")
        for index, line in enumerate(subtitle_lines):
            drawing.add(
                String(
                    x + w / 2,
                    y + h - 33 - (index * 10),
                    line,
                    textAnchor="middle",
                    fontName="ArialTR",
                    fontSize=8.0,
                    fillColor=colors.HexColor("#334155"),
                )
            )

    def arrow(x1, y1, x2, y2):
        drawing.add(Line(x1, y1, x2, y2, strokeColor=colors.HexColor("#2563eb"), strokeWidth=2))
        drawing.add(Polygon([x2, y2, x2 - 6, y2 + 3, x2 - 6, y2 - 3], fillColor=colors.HexColor("#2563eb"), strokeColor=colors.HexColor("#2563eb")))

    box(10, 165, 135, 56, colors.HexColor("#dbeafe"), "Oyuncu Katmanı", "PlayerCarController,\ninput")
    box(172, 165, 135, 56, colors.HexColor("#dcfce7"), "Araç Fiziği", "ArcadeVehicle")
    box(334, 165, 135, 56, colors.HexColor("#fee2e2"), "AI Katmanı", "PoliceCarAI,\nTrafficCarAI")
    box(10, 85, 135, 56, colors.HexColor("#ede9fe"), "Sahne Kurulumu", "CityChaseBootstrap")
    box(172, 85, 135, 56, colors.HexColor("#fef3c7"), "Oyun Yönetimi", "CityChaseGame")
    box(334, 85, 135, 56, colors.HexColor("#e0f2fe"), "Dünya Sistemleri", "Banka, altın,\nyayalar, UI")
    box(172, 8, 135, 50, colors.HexColor("#f1f5f9"), "Kamera ve Efekt", "CameraFollow,\nlabels, particles")

    arrow(145, 193, 172, 193)
    arrow(307, 193, 334, 193)
    arrow(77, 165, 77, 141)
    arrow(239, 165, 239, 141)
    arrow(401, 165, 401, 141)
    arrow(145, 113, 172, 113)
    arrow(307, 113, 334, 113)
    arrow(239, 85, 239, 58)

    drawing.add(String(240, 242, "Teknik Mimari Şeması", textAnchor="middle", fontName="ArialTR-Bold", fontSize=13, fillColor=colors.HexColor("#0f172a")))
    return drawing


def header_footer(canvas, doc):
    width, height = A4
    canvas.saveState()
    canvas.setFillColor(colors.HexColor("#0f172a"))
    canvas.rect(0, height - 0.8 * cm, width, 0.8 * cm, stroke=0, fill=1)
    canvas.setFillColor(colors.white)
    canvas.setFont("ArialTR-Bold", 9)
    canvas.drawString(1.9 * cm, height - 0.52 * cm, "City Chase Proje Raporu")
    canvas.setFillColor(colors.HexColor("#64748b"))
    canvas.setFont("ArialTR", 9)
    canvas.drawString(1.9 * cm, 1.05 * cm, f"{AUTHOR_NAME} - {STUDENT_NUMBER}")
    canvas.drawRightString(width - 1.9 * cm, 1.05 * cm, f"Sayfa {doc.page}")
    canvas.restoreState()


def build_report():
    register_fonts()
    styles = build_styles()
    story = []

    story.append(Spacer(1, 2.7 * cm))
    story.append(cover_table(styles))
    story.append(Spacer(1, 1.1 * cm))
    story.append(project_summary_drawing())
    story.append(PageBreak())

    story.append(para("1. Projenin Amacı ve Konsepti", styles, "SectionTR"))
    story.append(
        para(
            "City Chase, şehir temalı bir kovalamaca oyunudur. Oyuncu bir araba kullanarak geniş bir kent ortamında hareket eder, "
            "trafik ve polis baskısı altında yol alır, altın toplayarak puan kazanır ve banka hedefi doğrultusunda ilerler. "
            "Proje; aksiyon hissi, yönlendirme, takip mekanikleri ve etkileşimli şehir atmosferini bir araya getirmeyi amaçlamaktadır.",
            styles,
        )
    )
    story.append(
        Table(
            [
                [
                    card("Oyun Türü", "Üç boyutlu şehir içi araç kovalamaca ve görev tabanlı arcade oyun.", styles),
                    card("Ana Amaç", "Oyuncunun bankaya yönelmesi, puan toplaması ve polis baskısı altında hayatta kalması.", styles),
                ],
                [
                    card("Hedef Kitle", "Unity ile oyun geliştirme öğrenen ve proje temelli değerlendirme hazırlayan kullanıcılar.", styles),
                    card("Genel Yapı", "Runtime şehir üretimi, fizik tabanlı araç hareketi, AI takip ve etkileşim sistemleri.", styles),
                ],
            ],
            colWidths=[8 * cm, 8 * cm],
        )
    )

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("2. Oynanış Akışı", styles, "SectionTR"))
    story.append(
        para(
            "Oyuncu sahneye araçla başlar. Temel sürüş girdileri ile şehir içinde ilerler, banka yön oklarını takip eder, "
            "trafikte diğer araçlardan kaçınır, altın toplayarak puan kazanır ve gerektiğinde polis aracına karşı ateş ederek savunma yapar. "
            "Oynanış döngüsü aşağıdaki görselde özetlenmiştir.",
            styles,
        )
    )
    story.append(gameplay_flow_drawing())

    story.append(para("3. Sahne ve Dünya Tasarımı", styles, "SectionTR"))
    for text in [
        "Ana sahne `SampleScene` üzerinden çalışır ve şehir yapısı büyük ölçüde script ile üretilir.",
        "Yol grid sistemi, blok yerleşimi, park alanları, banka binası ve yön okları runtime sırasında oluşturulur.",
        "Şehir hissi oluşturmak için geniş zemin, yol şeritleri, bina blokları, banka yapısı ve kalabalık trafiğe uygun aktörler kullanılır.",
        "Oyuncunun hedefi daha rahat takip etmesi için hem yerde yön okları hem de araç üstü hedef oku kullanılır.",
    ]:
        story.append(bullet(text, styles))

    story.append(Spacer(1, 0.3 * cm))
    story.append(para("4. Ana Oyun Sistemleri", styles, "SectionTR"))
    systems = Table(
        [
            [para("<b>Sistem</b>", styles), para("<b>Açıklama</b>", styles), para("<b>Oyuna Katkısı</b>", styles)],
            [para("Araç Kontrolü", styles), para("Oyuncu aracı ok tuşları ile sürülür, fren ve yön kontrolü vardır.", styles), para("Temel oynanış omurgasını oluşturur.", styles)],
            [para("Polis Takibi", styles), para("Polis aracı oyuncuyu takip eder, yakın mesafede baskı uygular.", styles), para("Gerilim ve hedef baskısı yaratır.", styles)],
            [para("Trafik Sistemi", styles), para("Şehirde rota üzerinde gezen araçlar vardır.", styles), para("Ortamı canlı hale getirir ve oyuncuya engel oluşturur.", styles)],
            [para("Yaya Sistemi", styles), para("Belirli rotalarda dolaşan yayalar şehir atmosferini destekler.", styles), para("Kalabalık şehir hissini artırır.", styles)],
            [para("Banka Hedefi", styles), para("Oyuncunun yönlendirildiği ana görev noktasıdır.", styles), para("Oynanışa amaç ve son hedef kazandırır.", styles)],
            [para("Altın Toplama", styles), para("Yollara yerleştirilen altınlar puan sistemiyle ilişkilidir.", styles), para("Keşif ve ödül motivasyonu oluşturur.", styles)],
            [para("Ateş Etme", styles), para("Oyuncu mermi atabilir ve polis aracını etkileyebilir.", styles), para("Savunma ve aksiyon katmanı ekler.", styles)],
        ],
        colWidths=[3.5 * cm, 6.6 * cm, 5.6 * cm],
        repeatRows=1,
    )
    systems.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#dbeafe")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#93c5fd")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#bfdbfe")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(systems)

    story.append(PageBreak())
    story.append(para("5. Script Mimarisi", styles, "SectionTR"))
    story.append(
        para(
            "Projede script yapısı görev odaklı modüllere ayrılmıştır. Sahne kurulumu, araç fiziği, yapay zeka, mermi sistemi ve kullanıcı arayüzü "
            "farklı scriptler üzerinden ayrıştırılmıştır. Böylece proje okunabilir ve geliştirilebilir bir yapı kazanmıştır.",
            styles,
        )
    )
    story.append(architecture_drawing())

    inventory = Table(
        [
            [para("<b>Script</b>", styles), para("<b>Temel Görev</b>", styles)],
            [para("CityChaseBootstrap", styles), para("Şehir, banka, yollar, trafik, yayalar ve oyuncu/polis araçlarını kurar.", styles)],
            [para("ArcadeVehicle", styles), para("Araç hareket fiziğini, ivmeyi, dönüşü ve sürüş tepkilerini yönetir.", styles)],
            [para("PlayerCarController", styles), para("Oyuncu girdisini okur ve araca uygular; ateş etme sistemini çalıştırır.", styles)],
            [para("PoliceCarAI", styles), para("Polis aracının kovalamaca mantığını ve can sistemini yürütür.", styles)],
            [para("TrafficCarAI", styles), para("Trafik araçlarının rota takibini ve engel tepkisini sağlar.", styles)],
            [para("CityChaseGame", styles), para("HUD, skor, can ve oyun akışını yönetir.", styles)],
            [para("Projectile / VehicleImpactEffects", styles), para("Mermi etkileşimleri ve çarpışma efektlerini sağlar.", styles)],
            [para("PedestrianWalker / PedestrianAnimation", styles), para("Yaya hareketi ve animasyon akışını kurar.", styles)],
        ],
        colWidths=[5.5 * cm, 10.1 * cm],
        repeatRows=1,
    )
    inventory.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#ede9fe")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#c4b5fd")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#ddd6fe")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(inventory)

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("6. Projede Kullanılan Unity Kavramları ve Kullanım Yerleri", styles, "SectionTR"))
    concepts = Table(
        [
            [para("<b>Kavram</b>", styles), para("<b>Nerede Kullanıldı</b>", styles), para("<b>Açıklama</b>", styles)],
            [para("Prefab", styles), para("CityChaseBootstrap.cs, Assets/Resources/CityChase/Vehicles", styles), para("Oyuncu, polis ve trafik araçları prefab olarak tutulur; sahneye runtime sırasında yüklenir.", styles)],
            [para("Vector3 / Quaternion", styles), para("CityChaseBootstrap.cs, CameraFollow.cs, ArcadeVehicle.cs", styles), para("Araç spawn konumları, banka yönü, yol noktaları, kamera açısı ve dönüş hesapları için kullanılır.", styles)],
            [para("Partikül Efektleri", styles), para("VehicleImpactEffects.cs", styles), para("Araç çarpışmalarında kıvılcım ve etki hissi vermek için particle system üretilir.", styles)],
            [para("Instantiate", styles), para("CityChaseBootstrap.cs, VehicleImpactEffects.cs", styles), para("Araç prefabları, yaya modeli ve çarpışma efekti gibi runtime objeleri oluşturmak için kullanılır.", styles)],
            [para("RayCast", styles), para("ArcadeVehicle.cs, TrafficCarAI.cs, PoliceCarAI.cs, CameraFollow.cs", styles), para("Yer kontrolü, engel algılama, takip AI kararları ve kamera görüş hattı kontrolü için kullanılır.", styles)],
            [para("FixedUpdate / LateUpdate / DeltaTime", styles), para("ArcadeVehicle.cs, TrafficCarAI.cs, PoliceCarAI.cs, CameraFollow.cs, WorldBillboard.cs", styles), para("Fizik tabanlı hareketler FixedUpdate içinde, kamera ve dünya etiketleri LateUpdate içinde; zaman bağımsız akış için DeltaTime ile yönetilir.", styles)],
            [para("Trigger / Collision", styles), para("BankHeistObjective.cs, CollectibleGold.cs, Projectile.cs, TrafficCarAI.cs, PoliceCarAI.cs, VehicleImpactEffects.cs", styles), para("Banka alanı, altın toplama, mermi etkileşimi ve araç çarpışmaları trigger/collision olaylarıyla çalışır.", styles)],
            [para("Arrays", styles), para("CityChaseBootstrap.cs, TrafficCarAI.cs, PedestrianWalker.cs, Projectile.cs", styles), para("Rota noktaları Vector3 dizileriyle tutulur; trafik ve yaya dolaşımı bu diziler üzerinden yönetilir.", styles)],
            [para("NavigationMesh (NavMeshAgent)", styles), para("Final sürümde aktif kullanım yok", styles), para("Bu kavram başlangıçta düşünülmüştür; ancak geçerli navmesh uyarıları nedeniyle son yapıda yayalar manuel waypoint sistemi ile çalışacak şekilde bırakılmıştır.", styles)],
            [para("Animation / Animator", styles), para("PoliceSirenAnimation.cs, PedestrianAnimation.cs, Assets/Resources/CityChase/Animators/Pedestrian.controller", styles), para("Polis sireninde legacy Animation, yayalarda ise Animator tabanlı yürüyüş akışı kullanılır.", styles)],
        ],
        colWidths=[3.2 * cm, 5.2 * cm, 7.2 * cm],
        repeatRows=1,
    )
    concepts.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#dcfce7")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#86efac")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#bbf7d0")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(concepts)

    story.append(PageBreak())
    story.append(para("7. Kullanılan Varlıklar ve İçerikler", styles, "SectionTR"))
    for text in [
        "Araç modelleri `ARCADE - FREE Racing Car` paketinden alınan prefablar ile desteklenmiştir.",
        "Yaya sistemi için dışarıdan verilen `Peasant Girl Walking` modeli projeye dahil edilmiştir.",
        "Banka binası, yol okları, park alanları ve blok yapıları ağırlıklı olarak script ile üretilen primitive geometri üzerinden kurulmuştur.",
        "Oyuncu arayüzü; can, skor, polis canı, banka mesafesi ve süre bilgisini gösterecek şekilde oyun içinde çizilir.",
        "Dünya üzerindeki etiketler ve yön göstericiler, hedef takibini kolaylaştırmak için kullanılmıştır.",
    ]:
        story.append(bullet(text, styles))

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("8. Projenin Güçlü Yönleri", styles, "SectionTR"))
    strengths = Table(
        [
            [card("Dinamik Kurulum", "Şehir ve aktörler runtime sırasında üretildiği için proje esnek ve genişletilebilir bir yapıya sahiptir.", styles), card("Çok Katmanlı Oynanış", "Sürüş, takip, toplama, banka hedefi ve ateş etme mekanikleri tek oyunda birleşmiştir.", styles)],
            [card("Unity Kavramı Zenginliği", "Ders kapsamında beklenen pek çok Unity bileşeni ve oyun programlama yaklaşımı projede yer almaktadır.", styles), card("Geliştirmeye Açık Mimari", "Scriptler görev bazlı ayrıldığı için yeni görevler, yeni araçlar ve yeni AI katmanları eklemek mümkündür.", styles)],
        ],
        colWidths=[8 * cm, 8 * cm],
    )
    story.append(strengths)

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("9. Teknik Değerlendirme Notu", styles, "SectionTR"))
    story.append(
        para(
            "Projede inceleme sırasında sahne yerleşimi, kamera ve runtime kurulum katmanlarında teknik sorunlar tespit edilmiş; bu katmanlar düzeltilerek sistem daha kararlı hale getirilmiştir. "
            "Bu bölüm, projenin geliştirme sürecinde teknik iyileştirme yapıldığını belirtmek içindir; raporun ana odağı oyunun yapısı ve içeriğidir.",
            styles,
        )
    )

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("10. Sonuç", styles, "SectionTR"))
    story.append(
        para(
            "City Chase projesi; araç kontrolü, yapay zeka takibi, görev yönlendirmesi, etkileşimli şehir ortamı ve Unity'nin temel oyun geliştirme kavramlarını bir araya getiren kapsamlı bir oyun projesidir. "
            "Proje hem oynanış fikri hem de teknik katman çeşitliliği açısından güçlü bir uygulama örneği sunmaktadır. Bu rapor, oyunun amacını, sistemlerini ve teknik yapısını görsel destekli biçimde açıklayan proje odaklı resmi sürümdür.",
            styles,
        )
    )

    doc = SimpleDocTemplate(
        str(OUTPUT_PATH),
        pagesize=A4,
        leftMargin=1.9 * cm,
        rightMargin=1.9 * cm,
        topMargin=1.65 * cm,
        bottomMargin=1.65 * cm,
        title="City Chase Proje Raporu",
        author=AUTHOR_NAME,
    )
    doc.build(story, onFirstPage=header_footer, onLaterPages=header_footer)


def build_report_v2():
    register_fonts()
    styles = build_styles()
    story = []

    story.append(Spacer(1, 2.7 * cm))
    story.append(cover_table(styles))
    story.append(Spacer(1, 1.1 * cm))
    story.append(project_summary_drawing())
    story.append(PageBreak())

    story.append(para("1. Proje Adı, Projenin Amacı ve Oyun Türü", styles, "SectionTR"))
    story.append(
        Table(
            [
                [
                    card("Proje Adı", "City Chase", styles),
                    card("Projenin Amacı", "Oyuncuyu büyük bir şehir içinde banka hedefine yönlendiren, polis baskısı altında karar verme ve sürüş becerisi isteyen dinamik bir kovalamaca deneyimi oluşturmaktır.", styles),
                ],
                [
                    card("Oyun Türü", "Üç boyutlu şehir içi araç kovalamaca, görev tabanlı arcade ve aksiyon odaklı sürüş oyunu.", styles),
                    card("Genel Konsept", "Trafik, polis takibi, banka hedefi, altın toplama ve ateş etme sistemlerini tek akışta birleştiren oyun yapısı.", styles),
                ],
            ],
            colWidths=[8 * cm, 8 * cm],
        )
    )
    story.append(Spacer(1, 0.2 * cm))
    story.append(
        para(
            "City Chase, şehir temalı bir kovalamaca oyunudur. Oyuncu bir araba kullanarak geniş bir kent ortamında hareket eder, trafik ve polis baskısı altında yol alır, altın toplayarak puan kazanır ve banka hedefi doğrultusunda ilerler. Proje; aksiyon hissi, yönlendirme, takip mekanikleri ve etkileşimli şehir atmosferini bir araya getirmeyi amaçlamaktadır.",
            styles,
        )
    )

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("2. Kullanılan Teknolojiler", styles, "SectionTR"))
    technologies = Table(
        [
            [para("<b>Teknoloji / Bileşen</b>", styles), para("<b>Kullanım Amacı</b>", styles)],
            [para("Unity 2022.3", styles), para("Oyunun ana geliştirme ortamı, sahne yönetimi, fizik sistemi ve çalışma zamanı üretimi için kullanılmıştır.", styles)],
            [para("C#", styles), para("Araç kontrolü, yapay zeka, kullanıcı arayüzü, etkileşim ve oyun akışı scriptlerini geliştirmek için kullanılmıştır.", styles)],
            [para("Unity Rigidbody / Collider Sistemi", styles), para("Araç hareketi, çarpışma, trigger alanları ve fiziksel tepki yapısı için temel teknoloji olarak kullanılmıştır.", styles)],
            [para("Unity Particle System", styles), para("Çarpışma anlarında görsel etki ve oyun hissini güçlendiren efektler için kullanılmıştır.", styles)],
            [para("Animation / Animator", styles), para("Polis sireni ve yaya yürüyüş sistemi gibi animasyon ihtiyaçlarında kullanılmıştır.", styles)],
            [para("Prefab ve Resources Yapısı", styles), para("Araç, yaya ve bazı dinamik dünya nesnelerinin çalışma anında yüklenmesi ve çoğaltılması için kullanılmıştır.", styles)],
        ],
        colWidths=[5.3 * cm, 10.3 * cm],
        repeatRows=1,
    )
    technologies.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#e0f2fe")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#7dd3fc")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#bae6fd")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(technologies)

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("3. Oyun Mekaniği ve Oynanış Yapısı", styles, "SectionTR"))
    story.append(
        para(
            "Oyuncu sahneye araçla başlar. Temel sürüş girdileri ile şehir içinde ilerler, banka yön oklarını takip eder, trafikte diğer araçlardan kaçınır, altın toplayarak puan kazanır ve gerektiğinde polis aracına karşı ateş ederek savunma yapar. Oynanış döngüsü aşağıdaki görselde özetlenmiştir.",
            styles,
        )
    )
    story.append(gameplay_flow_drawing())

    story.append(para("4. Sahne Tasarımı ve Arayüz Yapısı", styles, "SectionTR"))
    for text in [
        "Ana sahne `SampleScene` üzerinden çalışır ve şehir yapısı büyük ölçüde script ile üretilir.",
        "Yol grid sistemi, blok yerleşimi, park alanları, banka binası ve yön okları runtime sırasında oluşturulur.",
        "Şehir hissi oluşturmak için geniş zemin, yol şeritleri, bina blokları, banka yapısı ve kalabalık trafiğe uygun aktörler kullanılır.",
        "Oyuncunun hedefi daha rahat takip etmesi için hem yerde yön okları hem de araç üstü hedef oku kullanılır.",
        "Arayüz tarafında can, skor, polis mesafesi, polis canı, banka mesafesi ve süre bilgisi oyun ekranında sürekli gösterilir.",
        "Kontrol paneli oyuncuya ok tuşları, fren ve ateş etme komutlarını açık biçimde sunarak oynanışı anlaşılır hale getirir.",
    ]:
        story.append(bullet(text, styles))

    story.append(Spacer(1, 0.3 * cm))
    story.append(para("5. Oyun Mekaniğini Oluşturan Ana Sistemler", styles, "SectionTR"))
    systems = Table(
        [
            [para("<b>Sistem</b>", styles), para("<b>Açıklama</b>", styles), para("<b>Oyuna Katkısı</b>", styles)],
            [para("Araç Kontrolü", styles), para("Oyuncu aracı ok tuşları ile sürülür, fren ve yön kontrolü vardır.", styles), para("Temel oynanış omurgasını oluşturur.", styles)],
            [para("Polis Takibi", styles), para("Polis aracı oyuncuyu takip eder, yakın mesafede baskı uygular.", styles), para("Gerilim ve hedef baskısı yaratır.", styles)],
            [para("Trafik Sistemi", styles), para("Şehirde rota üzerinde gezen araçlar vardır.", styles), para("Ortamı canlı hale getirir ve oyuncuya engel oluşturur.", styles)],
            [para("Yaya Sistemi", styles), para("Belirli rotalarda dolaşan yayalar şehir atmosferini destekler.", styles), para("Kalabalık şehir hissini artırır.", styles)],
            [para("Banka Hedefi", styles), para("Oyuncunun yönlendirildiği ana görev noktasıdır.", styles), para("Oynanışa amaç ve son hedef kazandırır.", styles)],
            [para("Altın Toplama", styles), para("Yollara yerleştirilen altınlar puan sistemiyle ilişkilidir.", styles), para("Keşif ve ödül motivasyonu oluşturur.", styles)],
            [para("Ateş Etme", styles), para("Oyuncu mermi atabilir ve polis aracını etkileyebilir.", styles), para("Savunma ve aksiyon katmanı ekler.", styles)],
        ],
        colWidths=[3.5 * cm, 6.6 * cm, 5.6 * cm],
        repeatRows=1,
    )
    systems.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#dbeafe")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#93c5fd")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#bfdbfe")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(systems)

    story.append(PageBreak())
    story.append(para("6. Kullanılan Scriptler ve Kod Mantığı", styles, "SectionTR"))
    story.append(
        para(
            "Projede script yapısı görev odaklı modüllere ayrılmıştır. Sahne kurulumu, araç fiziği, yapay zeka, mermi sistemi ve kullanıcı arayüzü farklı scriptler üzerinden ayrıştırılmıştır. Böylece proje okunabilir, takip edilebilir ve geliştirilebilir bir yapı kazanmıştır.",
            styles,
        )
    )
    story.append(architecture_drawing())

    inventory = Table(
        [
            [para("<b>Script</b>", styles), para("<b>Temel Görev ve Kod Mantığı</b>", styles)],
            [para("CityChaseBootstrap", styles), para("Şehir, banka, yollar, trafik, yayalar ve oyuncu/polis araçlarını kurar; oyunun dünyasını runtime sırasında üretir.", styles)],
            [para("ArcadeVehicle", styles), para("Araç hareket fiziğini, ivmeyi, dönüşü, hızlanma-fren dengesini ve fizik tabanlı sürüş hissini yönetir.", styles)],
            [para("PlayerCarController", styles), para("Oyuncu girdisini okur, araca uygular ve ateş etme komutunu oyuna bağlar.", styles)],
            [para("PoliceCarAI", styles), para("Polis aracının kovalamaca mantığını, hedef takibini ve hasar/can akışını yürütür.", styles)],
            [para("TrafficCarAI", styles), para("Trafik araçlarının rota takibini, temel engel algısını ve akış hareketini sağlar.", styles)],
            [para("CityChaseGame", styles), para("HUD, skor, can, hedef bilgisi, süre ve temel oyun akışını yönetir.", styles)],
            [para("Projectile / VehicleImpactEffects", styles), para("Mermi etkileşimleri, hasar iletimi ve çarpışma efektlerinin görünür hale gelmesini sağlar.", styles)],
            [para("PedestrianWalker / PedestrianAnimation", styles), para("Yaya hareketini, rota akışını ve animasyon döngüsünü kurar.", styles)],
            [para("CameraFollow / TargetPointer / WorldBillboard", styles), para("Kameranın hedefe bağlanması, banka yönlendirmesi ve dünya üstü etiketlerin okunabilir tutulması için kullanılır.", styles)],
        ],
        colWidths=[5.8 * cm, 9.8 * cm],
        repeatRows=1,
    )
    inventory.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#ede9fe")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#c4b5fd")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#ddd6fe")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(inventory)

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("7. Projede Kullanılan Unity Kavramları ve Kullanım Yerleri", styles, "SectionTR"))
    concepts = Table(
        [
            [para("<b>Kavram</b>", styles), para("<b>Nerede Kullanıldı</b>", styles), para("<b>Açıklama</b>", styles)],
            [para("Prefab", styles), para("CityChaseBootstrap.cs, Assets/Resources/CityChase/Vehicles", styles), para("Oyuncu, polis ve trafik araçları prefab olarak tutulur; sahneye runtime sırasında yüklenir.", styles)],
            [para("Vector3 / Quaternion", styles), para("CityChaseBootstrap.cs, CameraFollow.cs, ArcadeVehicle.cs", styles), para("Araç spawn konumları, banka yönü, yol noktaları, kamera açısı ve dönüş hesapları için kullanılır.", styles)],
            [para("Partikül Efektleri", styles), para("VehicleImpactEffects.cs", styles), para("Araç çarpışmalarında kıvılcım ve etki hissi vermek için particle system üretilir.", styles)],
            [para("Instantiate", styles), para("CityChaseBootstrap.cs, VehicleImpactEffects.cs", styles), para("Araç prefabları, yaya modeli ve çarpışma efekti gibi runtime objeleri oluşturmak için kullanılır.", styles)],
            [para("RayCast", styles), para("ArcadeVehicle.cs, TrafficCarAI.cs, PoliceCarAI.cs, CameraFollow.cs", styles), para("Yer kontrolü, engel algılama, takip AI kararları ve kamera görüş hattı kontrolü için kullanılır.", styles)],
            [para("FixedUpdate / LateUpdate / DeltaTime", styles), para("ArcadeVehicle.cs, TrafficCarAI.cs, PoliceCarAI.cs, CameraFollow.cs, WorldBillboard.cs", styles), para("Fizik tabanlı hareketler FixedUpdate içinde, kamera ve dünya etiketleri LateUpdate içinde; zaman bağımsız akış için DeltaTime ile yönetilir.", styles)],
            [para("Trigger / Collision", styles), para("BankHeistObjective.cs, CollectibleGold.cs, Projectile.cs, TrafficCarAI.cs, PoliceCarAI.cs, VehicleImpactEffects.cs", styles), para("Banka alanı, altın toplama, mermi etkileşimi ve araç çarpışmaları trigger/collision olaylarıyla çalışır.", styles)],
            [para("Arrays", styles), para("CityChaseBootstrap.cs, TrafficCarAI.cs, PedestrianWalker.cs, Projectile.cs", styles), para("Rota noktaları Vector3 dizileriyle tutulur; trafik ve yaya dolaşımı bu diziler üzerinden yönetilir.", styles)],
            [para("NavigationMesh (NavMeshAgent)", styles), para("Final sürümde aktif kullanım yok", styles), para("Bu kavram başlangıçta düşünülmüştür; ancak geçerli navmesh uyarıları nedeniyle son yapıda yayalar manuel waypoint sistemi ile çalışacak şekilde bırakılmıştır.", styles)],
            [para("Animation / Animator", styles), para("PoliceSirenAnimation.cs, PedestrianAnimation.cs, Assets/Resources/CityChase/Animators/Pedestrian.controller", styles), para("Polis sireninde legacy Animation, yayalarda ise Animator tabanlı yürüyüş akışı kullanılır.", styles)],
        ],
        colWidths=[3.2 * cm, 5.2 * cm, 7.2 * cm],
        repeatRows=1,
    )
    concepts.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#dcfce7")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#86efac")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#bbf7d0")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(concepts)

    story.append(PageBreak())
    story.append(para("8. Karşılaşılan Problemler ve Çözümleri", styles, "SectionTR"))
    problems = Table(
        [
            [para("<b>Karşılaşılan Problem</b>", styles), para("<b>Uygulanan Çözüm</b>", styles)],
            [para("Kamera bazı anlarda araç yerine sahne geometrisinin içine giriyor ve görüntü ters veya bozuk görünüyordu.", styles), para("Kamera takip yönü ve konum hesapları yeniden düzenlenerek aracın arkasından daha kararlı takip etmesi hedeflendi.", styles)],
            [para("Şehir objeleri ve çatı benzeri büyük bloklar yanlış yerleştiğinde oyuncu görüşünü kapatabiliyordu.", styles), para("Runtime sahne kurulumunda nesne konumlandırma mantığı gözden geçirilerek yerleşim daha kontrollü hale getirildi.", styles)],
            [para("NavMeshAgent denemeleri sırasında geçerli navmesh bulunamadığı için hata ve uyarılar oluşuyordu.", styles), para("Final yapıda yaya sistemi manuel waypoint akışına döndürülerek NavMesh kaynaklı kararsızlık azaltıldı.", styles)],
            [para("Trafik ve polis araçlarının bazı sürümlerde görünmemesi veya sahne dışında doğması problemi yaşanabiliyordu.", styles), para("Spawn noktaları ve runtime üretim sırası yeniden ele alınarak araçların görünür ve oynanabilir bölgede oluşması hedeflendi.", styles)],
            [para("PDF rapor içinde bazı şemalar sayfa genişliğini aşıyor ve kutular kesiliyordu.", styles), para("Şema kutuları daraltıldı, başlık konumları aşağı alındı ve tüm diyagramlar sayfa alanına uygun yeniden yerleştirildi.", styles)],
        ],
        colWidths=[7.4 * cm, 8.2 * cm],
        repeatRows=1,
    )
    problems.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#fee2e2")),
                ("BOX", (0, 0), (-1, -1), 0.8, colors.HexColor("#fca5a5")),
                ("INNERGRID", (0, 0), (-1, -1), 0.5, colors.HexColor("#fecaca")),
                ("LEFTPADDING", (0, 0), (-1, -1), 8),
                ("RIGHTPADDING", (0, 0), (-1, -1), 8),
                ("TOPPADDING", (0, 0), (-1, -1), 7),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 7),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
            ]
        )
    )
    story.append(problems)

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("9. Sonuç ve Geliştirme Önerileri", styles, "SectionTR"))
    story.append(
        para(
            "City Chase projesi; araç kontrolü, polis takibi, banka hedefi, altın toplama, trafik sistemi ve şehir atmosferini bir araya getiren kapsamlı bir Unity oyun uygulamasıdır. Proje hem ders kapsamındaki temel Unity kavramlarını göstermesi hem de oynanış odaklı bir yapı kurması açısından güçlü bir örnektir.",
            styles,
        )
    )
    story.append(Spacer(1, 0.18 * cm))
    story.append(para("Geliştirme Önerileri", styles, "SubSectionTR"))
    for text in [
        "Şehir görselliğini artırmak için daha detaylı bina kaplamaları, yol işaretleri ve aydınlatma çeşitleri eklenebilir.",
        "Polis takibi farklı zorluk seviyeleri ve birden fazla rakip araç sistemi ile daha dinamik hale getirilebilir.",
        "Görev yapısı genişletilerek banka dışında yeni hedef noktalar, zamanlı görevler ve ödül sistemleri eklenebilir.",
        "Ses efektleri, motor sesi, siren ve ortam kalabalık sesi ile oyunun atmosferi güçlendirilebilir.",
        "Menü, duraklatma ekranı ve oyun sonu özet ekranları ile kullanıcı arayüzü daha profesyonel hale getirilebilir.",
    ]:
        story.append(bullet(text, styles))

    story.append(Spacer(1, 0.35 * cm))
    story.append(para("10. Projenin Güçlü Yönleri", styles, "SectionTR"))
    strengths = Table(
        [
            [card("Dinamik Kurulum", "Şehir ve aktörler runtime sırasında üretildiği için proje esnek ve genişletilebilir bir yapıya sahiptir.", styles), card("Çok Katmanlı Oynanış", "Sürüş, takip, toplama, banka hedefi ve ateş etme mekanikleri tek oyunda birleşmiştir.", styles)],
            [card("Unity Kavramı Zenginliği", "Ders kapsamında beklenen pek çok Unity bileşeni ve oyun programlama yaklaşımı projede yer almaktadır.", styles), card("Geliştirmeye Açık Mimari", "Scriptler görev bazlı ayrıldığı için yeni görevler, yeni araçlar ve yeni AI katmanları eklemek mümkündür.", styles)],
        ],
        colWidths=[8 * cm, 8 * cm],
    )
    story.append(strengths)

    doc = SimpleDocTemplate(
        str(OUTPUT_PATH),
        pagesize=A4,
        leftMargin=1.9 * cm,
        rightMargin=1.9 * cm,
        topMargin=1.65 * cm,
        bottomMargin=1.65 * cm,
        title="City Chase Proje Raporu",
        author=AUTHOR_NAME,
    )
    doc.build(story, onFirstPage=header_footer, onLaterPages=header_footer)


if __name__ == "__main__":
    build_report_v2()
    print(OUTPUT_PATH)
