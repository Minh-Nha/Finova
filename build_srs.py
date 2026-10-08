from docx import Document
from docx.shared import Cm, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.enum.section import WD_SECTION_START
from pathlib import Path

OUT = Path(r"D:\Project\SRS_QuanLyTaiChinh_AI_HoanChinh.docx")

doc = Document()
sec = doc.sections[0]
sec.top_margin = Cm(2.2); sec.bottom_margin = Cm(2.0)
sec.left_margin = Cm(2.5); sec.right_margin = Cm(2.0)

styles = doc.styles
normal = styles['Normal']
normal.font.name = 'Times New Roman'; normal._element.rPr.rFonts.set(qn('w:eastAsia'), 'Times New Roman')
normal.font.size = Pt(13)
normal.paragraph_format.line_spacing = 1.25
normal.paragraph_format.space_after = Pt(5)
for name, size in [('Title', 20), ('Heading 1', 16), ('Heading 2', 14), ('Heading 3', 13)]:
    s = styles[name]; s.font.name = 'Times New Roman'; s._element.rPr.rFonts.set(qn('w:eastAsia'), 'Times New Roman')
    s.font.size = Pt(size); s.font.bold = True; s.font.color.rgb = RGBColor(0,0,0)
    s.paragraph_format.space_before = Pt(14 if name != 'Heading 3' else 9)
    s.paragraph_format.space_after = Pt(6)

def shade(cell, fill):
    tcPr = cell._tc.get_or_add_tcPr(); shd = OxmlElement('w:shd'); shd.set(qn('w:fill'), fill); tcPr.append(shd)

def border_table(table):
    tblPr = table._tbl.tblPr
    borders = OxmlElement('w:tblBorders')
    for edge in ('top','left','bottom','right','insideH','insideV'):
        el = OxmlElement(f'w:{edge}'); el.set(qn('w:val'),'single'); el.set(qn('w:sz'),'4'); el.set(qn('w:color'),'D9D9D9'); borders.append(el)
    tblPr.append(borders)

def set_cell_text(cell, text, bold=False, color=None):
    cell.text = ''
    p = cell.paragraphs[0]; p.paragraph_format.space_after = Pt(0); p.paragraph_format.space_before = Pt(0)
    r = p.add_run(str(text)); r.bold = bold; r.font.name = 'Times New Roman'; r._element.rPr.rFonts.set(qn('w:eastAsia'),'Times New Roman'); r.font.size = Pt(13)
    if color: r.font.color.rgb = RGBColor(*color)
    cell.vertical_alignment = WD_CELL_VERTICAL_ALIGNMENT.CENTER

def table(headers, rows, widths=None):
    t = doc.add_table(rows=1, cols=len(headers)); t.alignment = WD_TABLE_ALIGNMENT.CENTER; t.style = 'Table Grid'; border_table(t)
    for i, h in enumerate(headers):
        set_cell_text(t.rows[0].cells[i], h, True, (255,255,255)); shade(t.rows[0].cells[i], '1F4E78')
        if widths: t.rows[0].cells[i].width = Cm(widths[i])
    header_pr = t.rows[0]._tr.get_or_add_trPr()
    header_repeat = OxmlElement('w:tblHeader')
    header_repeat.set(qn('w:val'), 'true')
    header_pr.append(header_repeat)
    for ri, row in enumerate(rows):
        cells=t.add_row().cells
        for i, value in enumerate(row):
            set_cell_text(cells[i], value)
            if ri % 2 == 1: shade(cells[i], 'F3F7FA')
            if widths: cells[i].width = Cm(widths[i])
    for row in t.rows:
        trPr = row._tr.get_or_add_trPr()
        keep = OxmlElement('w:cantSplit')
        trPr.append(keep)
    doc.add_paragraph().paragraph_format.space_after = Pt(3)
    return t

def p(text='', bold_lead=None):
    para = doc.add_paragraph()
    para.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    para.paragraph_format.first_line_indent = Cm(0.75)
    if bold_lead and text.startswith(bold_lead):
        r=para.add_run(bold_lead); r.bold=True; para.add_run(text[len(bold_lead):])
    else: para.add_run(text)
    return para

def bullet(text, level=0):
    para=doc.add_paragraph(style='List Bullet' if level==0 else 'List Bullet 2')
    para.paragraph_format.space_after=Pt(1); para.add_run(text)
    return para

def h(text, level=1):
    return doc.add_heading(text, level=level)

def page_break(): doc.add_page_break()

# Cover
for _ in range(4): doc.add_paragraph()
title=doc.add_paragraph(); title.alignment=WD_ALIGN_PARAGRAPH.CENTER
title.paragraph_format.space_after = Pt(12)
tr=title.add_run('ĐẶC TẢ YÊU CẦU PHẦN MỀM'); tr.bold=True; tr.font.name='Times New Roman'; tr._element.rPr.rFonts.set(qn('w:eastAsia'),'Times New Roman'); tr.font.size=Pt(20)
sub=doc.add_paragraph(); sub.alignment=WD_ALIGN_PARAGRAPH.CENTER; r=sub.add_run('ỨNG DỤNG QUẢN LÝ TÀI CHÍNH CÁ NHÂN CÓ HỖ TRỢ AI'); r.bold=True; r.font.size=Pt(16)
doc.add_paragraph()
table(['Thông tin','Nội dung'],[
    ['Tên tài liệu','Software Requirements Specification (SRS)'],
    ['Phiên bản','1.0'],
    ['Nền tảng','PC/Desktop'],
    ['Ngày lập','01/10/2026'],
    ['Trạng thái','Bản đặc tả phục vụ phân tích, thiết kế và kiểm thử'],
], [4.2, 11.5])
for _ in range(8): doc.add_paragraph()
q=doc.add_paragraph(); q.alignment=WD_ALIGN_PARAGRAPH.CENTER; q.add_run('Tài liệu mô tả các yêu cầu chức năng và phi chức năng của hệ thống.').italic=True
page_break()

h('LỊCH SỬ THAY ĐỔI', 1)
table(['Phiên bản','Ngày','Nội dung thay đổi','Người lập'], [['1.0','01/10/2026','Soạn mới đặc tả yêu cầu phần mềm cho ứng dụng quản lý tài chính cá nhân có hỗ trợ AI.','Nhóm thực hiện']], [2.2,3,8,2.5])
h('MỤC LỤC',1)
for item in [
'1. GIỚI THIỆU', '1.1 Mục đích', '1.2 Đối tượng dự kiến', '1.3 Mục đích sử dụng tài liệu', '1.4 Phạm vi sản phẩm', '1.5 Định nghĩa và từ viết tắt', '1.6 Mục tiêu đề tài', '1.7 Phạm vi thực hiện của đề tài',
'2. MÔ TẢ CHUNG', '2.1 Góc nhìn sản phẩm', '2.2 Nhu cầu người dùng', '2.3 Nhóm người dùng', '2.4 Môi trường vận hành', '2.5 Giả định và sự phụ thuộc',
'3. CÁC TÍNH NĂNG VÀ YÊU CẦU HỆ THỐNG', '3.1 Yêu cầu chức năng', '3.2 Yêu cầu giao diện bên ngoài', '3.3 Yêu cầu dữ liệu và quy tắc nghiệp vụ', '3.4 Yêu cầu phi chức năng', '4. TIÊU CHÍ NGHIỆM THU VÀ PHẠM VI KHÔNG THỰC HIỆN']:
    pp=doc.add_paragraph(); pp.paragraph_format.space_after=Pt(2); pp.add_run(item)
page_break()

h('1. GIỚI THIỆU',1)
h('1.1 Mục đích',2)
p('Tài liệu này đặc tả yêu cầu phần mềm cho Ứng dụng quản lý tài chính cá nhân có hỗ trợ AI. Tài liệu là cơ sở thống nhất giữa nhóm phân tích, phát triển, kiểm thử và giảng viên hướng dẫn về phạm vi, hành vi mong đợi, dữ liệu cần quản lý và các tiêu chí chấp nhận của hệ thống.')
h('1.2 Đối tượng dự kiến',2)
table(['Đối tượng','Nhu cầu sử dụng tài liệu'],[
['Nhóm phát triển','Thiết kế kiến trúc, cơ sở dữ liệu, giao diện và triển khai các chức năng.'],
['Nhóm kiểm thử','Xây dựng ca kiểm thử từ yêu cầu và tiêu chí nghiệm thu.'],
['Giảng viên hoặc người duyệt','Đánh giá mức độ đáp ứng mục tiêu và phạm vi đồ án.'],
['Người dùng cuối','Hiểu các chức năng hệ thống cung cấp và giới hạn sử dụng.'],
], [4.4,11.3])
h('1.3 Mục đích sử dụng tài liệu',2)
p('Tài liệu được sử dụng trong suốt vòng đời phát triển: làm căn cứ để xác nhận yêu cầu, thiết kế chức năng, lập kế hoạch kiểm thử, đối chiếu sản phẩm hoàn thành và quản lý thay đổi yêu cầu.')
h('1.4 Phạm vi sản phẩm',2)
p('Hệ thống là ứng dụng PC/Desktop giúp người dùng ghi nhận, theo dõi và phân tích tài chính cá nhân. Người dùng có thể quản lý tài khoản tiền, giao dịch thu chi, chuyển tiền nội bộ, ngân sách, mục tiêu tài chính, giao dịch định kỳ và báo cáo. Thành phần AI hỗ trợ phân tích thói quen chi tiêu, phát hiện xu hướng hoặc bất thường, cảnh báo nguy cơ vượt ngân sách, đề xuất tiết kiệm và trả lời câu hỏi dựa trên dữ liệu tài chính đã lưu.')
h('1.5 Định nghĩa và từ viết tắt',2)
table(['Thuật ngữ','Diễn giải'],[
['SRS','Software Requirements Specification - Tài liệu đặc tả yêu cầu phần mềm.'],
['AI','Trí tuệ nhân tạo; trong hệ thống dùng để phân tích và hỗ trợ ra quyết định.'],
['Giao dịch','Bản ghi phát sinh thu nhập, chi tiêu hoặc chuyển tiền.'],
['Tài khoản tài chính','Nguồn tiền do người dùng quản lý: tiền mặt, tài khoản ngân hàng hoặc ví điện tử.'],
['Ngân sách','Hạn mức chi tiêu theo thời gian, có thể áp dụng tổng thể hoặc theo danh mục.'],
['Mục tiêu tài chính','Mục tiêu tích lũy tiền với số tiền cần đạt và thời hạn hoàn thành.'],
['AI Chat','Giao diện hội thoại cho phép hỏi về dữ liệu tài chính cá nhân.'],
], [4.4,11.3])

h('1.6 Mục tiêu đề tài',2)
h('1.6.1 Mục tiêu tổng quát',3)
p('Xây dựng một ứng dụng PC hỗ trợ người dùng theo dõi, kiểm soát và phân tích tình hình tài chính cá nhân một cách thuận tiện, trực quan và hiệu quả. Ứng dụng cung cấp một nơi thống nhất để quản lý nguồn tiền, ghi nhận các khoản thu nhập và chi tiêu, phân loại giao dịch, thiết lập ngân sách, theo dõi mục tiêu tài chính và xem báo cáo thống kê. Qua đó, người dùng có cơ sở rõ ràng hơn để nhận biết tình trạng thu chi và chủ động điều chỉnh hành vi tài chính của mình.')
p('Bên cạnh các chức năng quản lý tài chính cơ bản, hệ thống tích hợp AI nhằm phân tích dữ liệu tài chính và hỗ trợ người dùng tham khảo khi đưa ra quyết định. AI phân tích thói quen thu chi, nhận diện xu hướng và danh mục chi tiêu bất thường, cảnh báo nguy cơ vượt ngân sách, đề xuất phương án kiểm soát chi tiêu và mức tiết kiệm phù hợp, đồng thời hỗ trợ dự đoán xu hướng tài chính trên dữ liệu lịch sử. AI Chat cho phép người dùng trao đổi trực tiếp và đặt câu hỏi về tình hình tài chính cá nhân từ dữ liệu đã lưu trong hệ thống.')
h('1.6.2 Mục tiêu cụ thể',3)
objectives = [
('Quản lý người dùng','Đăng ký, đăng nhập, đăng xuất; quản lý thông tin cá nhân và trạng thái tài khoản; bảo đảm dữ liệu tài chính của mỗi người dùng tách biệt và bảo mật.'),
('Quản lý tài khoản tài chính','Tạo và quản lý tài khoản tiền mặt, tài khoản ngân hàng, ví điện tử; theo dõi số dư từng tài khoản, tổng tiền sở hữu và biến động số dư sau giao dịch.'),
('Quản lý thu nhập và chi tiêu','Ghi nhận, chỉnh sửa, xóa giao dịch; phân loại chi tiêu như ăn uống, đi lại, mua sắm, giải trí, hóa đơn, học tập và phân loại thu nhập như lương, thưởng, làm thêm, thu nhập khác.'),
('Quản lý chuyển tiền','Chuyển tiền giữa các tài khoản thuộc cùng người dùng; ghi nhận nguồn, đích, số tiền, thời gian, lịch sử và cập nhật số dư mà không nhầm lẫn với khoản chi.'),
('Quản lý ngân sách','Thiết lập ngân sách theo tháng hoặc khoảng thời gian, theo tổng chi hoặc danh mục; theo dõi mức sử dụng, tỷ lệ phần trăm và cảnh báo trước hoặc khi vượt hạn mức.'),
('Quản lý mục tiêu tài chính','Tạo mục tiêu, nhập số tiền cần đạt, thời hạn và số tiền tích lũy; hiển thị tiến độ, số tiền còn thiếu và trạng thái hoàn thành.'),
('Quản lý giao dịch định kỳ','Khai báo khoản thu chi theo ngày, tuần hoặc tháng cho các chi phí lặp lại như tiền nhà, điện, nước, Internet, dịch vụ; nhắc trước kỳ phát sinh để người dùng dự tính chi phí tương lai.'),
('Thống kê và báo cáo','Tổng hợp thu nhập, chi tiêu và số tiền còn lại; so sánh theo ngày, tuần, tháng, năm; trực quan hóa chi tiêu theo danh mục và biến động số dư bằng biểu đồ.'),
('Tích hợp AI','Phân tích lịch sử giao dịch, thói quen chi tiêu, nhóm chi tiêu lớn và nguy cơ vượt ngân sách; đề xuất kiểm soát chi tiêu, tiết kiệm, dự đoán xu hướng và trả lời câu hỏi qua AI Chat.'),
]
table(['Nhóm mục tiêu','Nội dung cần đạt'], objectives, [4.7,11.0])
h('1.7 Phạm vi thực hiện của đề tài',2)
p('Hệ thống được xây dựng và kiểm thử trong môi trường máy tính cá nhân, phù hợp quy mô đồ án. Phạm vi thực hiện bao gồm quản lý dữ liệu tài chính cá nhân, tổng hợp và trực quan hóa dữ liệu, tích hợp AI ở mức hỗ trợ ra quyết định, và AI Chat sử dụng ngôn ngữ tự nhiên. Kết quả phân tích, dự đoán và đề xuất của AI chỉ mang tính tham khảo, không thay thế quyết định tài chính của người dùng.')

h('2. MÔ TẢ CHUNG',1)
h('2.1 Góc nhìn sản phẩm',2)
p('Đây là phần mềm mới, vận hành độc lập trên máy tính cá nhân. Hệ thống lưu dữ liệu riêng theo từng người dùng và không kết nối trực tiếp với ngân hàng, ví điện tử hoặc tổ chức tài chính. Số dư trong ứng dụng là số dư do người dùng nhập và được cập nhật từ các giao dịch trong hệ thống.')
h('2.2 Nhu cầu người dùng',2)
bullet('Ghi nhận nhanh các khoản thu, chi và kiểm tra số dư của từng nguồn tiền.')
bullet('Hiểu khoản tiền đang được chi vào đâu, so sánh các giai đoạn và nhận biết danh mục chi tiêu cao.')
bullet('Lập ngân sách, theo dõi tiến độ sử dụng và nhận cảnh báo sớm khi có nguy cơ vượt hạn mức.')
bullet('Theo đuổi mục tiêu tiết kiệm dựa trên tiến độ tích lũy rõ ràng.')
bullet('Nhận phân tích và gợi ý có cơ sở từ lịch sử dữ liệu, nhưng vẫn tự quyết định tài chính.')
h('2.3 Nhóm người dùng',2)
table(['Vai trò','Quyền và trách nhiệm'],[
['Người dùng','Đăng ký, quản lý dữ liệu tài chính cá nhân, xem báo cáo và sử dụng AI Chat trên dữ liệu của chính mình.'],
['Quản trị viên hệ thống','Quản lý trạng thái tài khoản khi hệ thống có triển khai vai trò quản trị; không được xem dữ liệu tài chính chi tiết nếu không có cơ chế ủy quyền rõ ràng.'],
], [4.4,11.3])
h('2.4 Môi trường vận hành',2)
table(['Hạng mục','Yêu cầu'],[
['Thiết bị','Máy tính cá nhân hoặc laptop có bàn phím, chuột và màn hình.'],
['Nền tảng','Ứng dụng Desktop chạy trên hệ điều hành máy tính phổ biến.'],
['Lưu trữ','Cơ sở dữ liệu cục bộ hoặc máy chủ nội bộ theo kiến trúc được chọn.'],
['Kết nối mạng','Cần khi sử dụng dịch vụ AI trực tuyến; các chức năng quản lý dữ liệu cơ bản có thể hoạt động theo thiết kế triển khai.'],
], [4.4,11.3])
h('2.5 Giả định và sự phụ thuộc',2)
bullet('Người dùng nhập dữ liệu giao dịch đúng và đầy đủ; AI chỉ có thể phân tích trong phạm vi dữ liệu hiện có.')
bullet('Nếu dùng dịch vụ AI bên ngoài, hệ thống phụ thuộc vào kết nối mạng, khóa truy cập hợp lệ và chính sách của nhà cung cấp AI.')
bullet('Mọi số tiền được biểu diễn bằng VNĐ trong phiên bản đầu; hỗ trợ đa tiền tệ là hạng mục mở rộng.')
bullet('Người dùng chịu trách nhiệm với quyết định tài chính; kết quả AI chỉ mang tính tham khảo.')

page_break()
h('3. CÁC TÍNH NĂNG VÀ YÊU CẦU HỆ THỐNG',1)
h('3.1 Yêu cầu chức năng',2)
p('Các yêu cầu dưới đây được đánh mã để thuận tiện cho việc truy vết khi thiết kế và kiểm thử. Mức ưu tiên Cao là bắt buộc cho phiên bản đồ án; Trung bình có thể thực hiện sau khi chức năng cốt lõi ổn định.')

reqs = [
('FR-01','Đăng ký, đăng nhập và quản lý hồ sơ','Cao','Hệ thống cho phép người dùng đăng ký bằng thông tin hợp lệ; đăng nhập, đăng xuất; cập nhật họ tên, email và thông tin hồ sơ; đổi mật khẩu; quản lý trạng thái tài khoản. Dữ liệu tài chính của mỗi người dùng phải được tách biệt.'),
('FR-02','Quản lý tài khoản tài chính','Cao','Người dùng tạo, xem, sửa, xóa hoặc ngừng sử dụng tài khoản tiền mặt, ngân hàng và ví điện tử; nhập số dư ban đầu; xem số dư hiện tại từng tài khoản và tổng số dư toàn bộ.'),
('FR-03','Quản lý thu nhập và chi tiêu','Cao','Người dùng tạo, sửa, xóa giao dịch thu hoặc chi; chọn tài khoản, danh mục, số tiền, ngày giờ, nội dung; tìm kiếm và lọc theo thời gian, loại giao dịch, tài khoản hoặc danh mục.'),
('FR-04','Quản lý chuyển tiền nội bộ','Cao','Người dùng chuyển tiền giữa hai tài khoản khác nhau của chính mình. Hệ thống ghi nhận nguồn, đích, số tiền, thời điểm và ghi chú; cập nhật đồng thời số dư hai tài khoản; không tính chuyển tiền vào tổng thu hoặc tổng chi.'),
('FR-05','Quản lý danh mục','Cao','Hệ thống cung cấp danh mục mặc định cho thu và chi. Người dùng có thể thêm, sửa, ẩn hoặc khôi phục danh mục cá nhân; không được xóa danh mục đang có giao dịch nếu chưa chuyển đổi dữ liệu liên quan.'),
('FR-06','Quản lý ngân sách','Cao','Người dùng thiết lập ngân sách theo tháng hoặc khoảng thời gian, theo tổng chi hoặc theo danh mục. Hệ thống hiển thị số đã chi, số còn lại, tỷ lệ sử dụng và cảnh báo khi đạt ngưỡng cảnh báo hoặc vượt ngân sách.'),
('FR-07','Quản lý mục tiêu tài chính','Trung bình','Người dùng tạo mục tiêu gồm tên, số tiền mục tiêu, số tiền đã tích lũy, thời hạn và ghi chú. Hệ thống hiển thị số tiền còn thiếu, tỷ lệ hoàn thành, trạng thái trễ hạn hoặc hoàn thành.'),
('FR-08','Quản lý giao dịch định kỳ','Trung bình','Người dùng khai báo giao dịch thu/chi lặp theo ngày, tuần hoặc tháng, ngày bắt đầu và ngày kết thúc tùy chọn. Hệ thống nhắc người dùng trước ngày đến hạn và tạo giao dịch theo cơ chế được cấu hình.'),
('FR-09','Thống kê và báo cáo','Cao','Hệ thống tổng hợp thu nhập, chi tiêu, số tiền còn lại, biến động số dư và phân bổ chi tiêu theo danh mục. Người dùng chọn khoảng thời gian ngày, tuần, tháng, năm hoặc tự chọn; xem bảng và biểu đồ trực quan.'),
('FR-10','Phân tích và cảnh báo AI','Cao','AI phân tích lịch sử thu chi, nhận diện danh mục chiếm tỷ trọng cao, xu hướng tăng giảm, giao dịch bất thường và nguy cơ vượt ngân sách; đưa ra gợi ý kiểm soát chi tiêu, mức tiết kiệm tham khảo và dự đoán xu hướng khi đủ dữ liệu.'),
('FR-11','AI Chat về tài chính cá nhân','Trung bình','Người dùng hỏi bằng ngôn ngữ tự nhiên về các số liệu, ngân sách, xu hướng và gợi ý tài chính trong dữ liệu của chính mình. Hệ thống chỉ cung cấp ngữ cảnh dữ liệu của đúng người dùng đang đăng nhập, nêu rõ dữ liệu và khoảng thời gian được dùng khi phù hợp.'),
('FR-12','Thông báo và nhắc nhở','Trung bình','Hệ thống hiển thị thông báo trong ứng dụng cho giao dịch định kỳ sắp đến hạn, ngân sách gần chạm ngưỡng, ngân sách bị vượt và mục tiêu sắp đến hạn.'),
]
table(['Mã','Chức năng','Ưu tiên','Yêu cầu'], reqs, [1.6,4.1,2.0,8.0])

h('3.1.1 Luồng nghiệp vụ chính',3)
flows=[
['UC-01 Ghi nhận chi tiêu','Người dùng đã đăng nhập, có ít nhất một tài khoản tài chính.','Chọn Thêm giao dịch → chọn loại Chi → nhập số tiền, tài khoản, danh mục, thời gian và nội dung → nhấn Lưu.','Kiểm tra số tiền lớn hơn 0, tài khoản và danh mục hợp lệ → lưu giao dịch → giảm số dư tài khoản → cập nhật báo cáo, ngân sách và dữ liệu phân tích.','Nếu thiếu trường bắt buộc hoặc số tiền không hợp lệ, hệ thống không lưu và hiển thị thông báo rõ ràng.'],
['UC-02 Chuyển tiền','Người dùng đã đăng nhập, có ít nhất hai tài khoản đang hoạt động.','Chọn Chuyển tiền → chọn tài khoản nguồn, tài khoản nhận → nhập số tiền và thời gian → xác nhận.','Kiểm tra nguồn và đích khác nhau, số tiền lớn hơn 0, số dư nguồn đủ theo quy tắc hệ thống → tạo một bản ghi chuyển tiền → giảm nguồn, tăng đích.','Nếu nguồn không đủ tiền, hệ thống từ chối thao tác và không thay đổi số dư.'],
['UC-03 Thiết lập ngân sách','Người dùng đã đăng nhập.','Chọn Ngân sách → chọn kỳ áp dụng, phạm vi tổng thể hoặc danh mục → nhập hạn mức và ngưỡng cảnh báo → lưu.','Kiểm tra thời gian hợp lệ, hạn mức lớn hơn 0 → lưu ngân sách → tính lại mức sử dụng từ giao dịch chi trong kỳ.','Nếu ngân sách trùng phạm vi và kỳ áp dụng, hệ thống yêu cầu cập nhật bản ghi hiện có hoặc xác nhận thay thế.'],
['UC-04 Hỏi AI Chat','Người dùng đã đăng nhập và đồng ý sử dụng AI.','Mở AI Chat → nhập câu hỏi → gửi.','Xác định ý định → truy xuất dữ liệu thuộc người dùng trong phạm vi cần thiết → gửi ngữ cảnh tối thiểu cho mô-đun AI → hiển thị câu trả lời và lưu lịch sử hội thoại theo chính sách.','Khi dữ liệu không đủ, AI phải nêu rõ giới hạn thay vì khẳng định thiếu căn cứ.'],
]
table(['Use case','Điều kiện tiên quyết','Luồng người dùng','Phản hồi hệ thống','Ngoại lệ'], flows, [2.2,3.4,4.3,4.6,4.3])

h('3.2 Yêu cầu giao diện bên ngoài',2)
h('3.2.1 Giao diện người dùng',3)
table(['Màn hình','Thành phần bắt buộc','Hành vi mong đợi'],[
['Đăng nhập/Đăng ký','Ô thông tin tài khoản, mật khẩu, nút đăng nhập/đăng ký, liên kết quên mật khẩu.','Hiển thị lỗi xác thực cụ thể nhưng không tiết lộ thông tin nhạy cảm.'],
['Trang tổng quan','Tổng số dư, tổng thu, tổng chi, số dư còn lại, cảnh báo ngân sách, biểu đồ tóm tắt.','Các chỉ số phản ánh đúng khoảng thời gian được chọn.'],
['Giao dịch','Danh sách giao dịch, bộ lọc, tìm kiếm, nút thêm/sửa/xóa.','Sau thao tác thành công, danh sách và số dư hiển thị được cập nhật.'],
['Ngân sách và mục tiêu','Danh sách, tiến độ, hạn mức, thanh tiến độ và trạng thái cảnh báo.','Tỷ lệ được làm tròn nhất quán, không vượt quá 100% khi hiển thị tiến độ mục tiêu.'],
['Báo cáo','Bộ chọn khoảng thời gian, thẻ số liệu, bảng tổng hợp, biểu đồ danh mục/xu hướng.','Biểu đồ có nhãn hoặc chú giải để không phụ thuộc riêng vào màu sắc.'],
['AI Chat','Vùng hội thoại, ô nhập, nút gửi, trạng thái đang xử lý, thông tin giới hạn AI.','Không hiển thị nội dung của tài khoản khác; trả lời nêu rõ tính tham khảo khi đưa ra khuyến nghị.'],
], [3.1,6.2,9.5])
h('3.2.2 Giao diện phần mềm và truyền thông',3)
bullet('Cơ sở dữ liệu phải cung cấp cơ chế truy vấn, thêm, sửa và xóa dữ liệu theo định danh người dùng.')
bullet('Nếu tích hợp dịch vụ AI qua API, giao tiếp phải dùng kết nối bảo mật; khóa truy cập không được ghi cứng trong mã nguồn hoặc hiển thị trên giao diện.')
bullet('Hệ thống không tích hợp API ngân hàng, ví điện tử hoặc cổng thanh toán trong phạm vi này.')

h('3.3 Yêu cầu dữ liệu và quy tắc nghiệp vụ',2)
h('3.3.1 Dữ liệu cốt lõi',3)
table(['Thực thể','Thuộc tính chính','Ràng buộc'],[
['Người dùng','Mã, tên, email/tên đăng nhập, mật khẩu băm, trạng thái, ngày tạo.','Tên đăng nhập hoặc email không trùng; mật khẩu không lưu dạng rõ.'],
['Tài khoản tài chính','Mã, người dùng sở hữu, tên, loại, số dư ban đầu, số dư hiện tại, trạng thái.','Thuộc đúng một người dùng; tên không trùng trong phạm vi một người dùng.'],
['Giao dịch','Mã, người dùng, loại, tài khoản, danh mục, số tiền, thời gian, nội dung.','Số tiền > 0; loại là Thu hoặc Chi; không được gán sang người dùng khác.'],
['Chuyển tiền','Mã, người dùng, tài khoản nguồn, tài khoản nhận, số tiền, thời gian, ghi chú.','Nguồn khác đích; số tiền > 0; cả hai tài khoản thuộc cùng người dùng.'],
['Ngân sách','Mã, người dùng, kỳ áp dụng, phạm vi/danh mục, hạn mức, ngưỡng cảnh báo.','Hạn mức > 0; kỳ bắt đầu không sau kỳ kết thúc.'],
['Mục tiêu','Mã, người dùng, tên, số tiền mục tiêu, tích lũy, thời hạn, trạng thái.','Số tiền mục tiêu > 0; tích lũy không âm.'],
], [3.1,8.2,7.5])
h('3.3.2 Quy tắc nghiệp vụ',3)
for item in [
'BR-01: Mỗi bản ghi tài chính phải gắn với một người dùng; người dùng chỉ được xem và thao tác dữ liệu của mình.',
'BR-02: Số dư hiện tại được cập nhật nhất quán sau khi thêm, sửa hoặc xóa giao dịch; việc sửa/xóa phải hoàn tác ảnh hưởng của dữ liệu cũ trước khi áp dụng dữ liệu mới.',
'BR-03: Chuyển tiền nội bộ không làm thay đổi tổng tài sản và không được tính vào tổng thu nhập hoặc tổng chi tiêu.',
'BR-04: Chi tiêu được tính vào ngân sách khi giao dịch thuộc kỳ áp dụng và khớp phạm vi ngân sách tổng thể hoặc danh mục.',
'BR-05: Giao dịch định kỳ đã sinh phải giữ liên kết với mẫu định kỳ để tránh tạo trùng khi hệ thống chạy lại.',
'BR-06: AI chỉ sử dụng dữ liệu đã được người dùng cho phép trong phiên làm việc; không được coi câu trả lời AI là quyết định tài chính chuyên nghiệp.',
]: bullet(item)

h('3.4 Yêu cầu phi chức năng',2)
table(['Mã','Nhóm','Yêu cầu'],[
['NFR-01','Bảo mật','Mật khẩu phải được băm trước khi lưu. Phiên đăng nhập phải được xác thực. Các truy vấn dữ liệu phải luôn giới hạn theo người dùng hiện tại.'],
['NFR-02','Riêng tư','Không hiển thị, chia sẻ hay đưa dữ liệu của người dùng khác vào báo cáo hoặc AI Chat. Khi truyền dữ liệu đến dịch vụ AI, chỉ gửi phần dữ liệu cần thiết cho mục đích trả lời.'],
['NFR-03','Hiệu năng','Với dữ liệu thông thường của một người dùng, thao tác mở danh sách, lọc giao dịch và tính báo cáo phải phản hồi trong thời gian hợp lý; giao diện cần thông báo trạng thái khi AI xử lý lâu.'],
['NFR-04','Tính đúng đắn','Các cập nhật liên quan đến giao dịch và số dư phải có tính toàn vẹn: không được để trạng thái chỉ cập nhật một phía khi thao tác thất bại.'],
['NFR-05','Khả dụng','Giao diện dùng tiếng Việt, điều hướng rõ ràng, trường bắt buộc được đánh dấu và lỗi nhập liệu dễ hiểu.'],
['NFR-06','Độ tin cậy','Hệ thống phải xử lý lỗi kết nối AI hoặc cơ sở dữ liệu bằng thông báo thân thiện và không làm mất dữ liệu đã lưu thành công.'],
['NFR-07','Bảo trì','Mô-đun quản lý tài chính, báo cáo và AI nên tách rời để có thể thay đổi nhà cung cấp AI mà không ảnh hưởng các chức năng cốt lõi.'],
['NFR-08','Sao lưu','Thiết kế cần cho phép sao lưu và phục hồi dữ liệu theo cơ chế triển khai; thao tác phục hồi không được ghi đè âm thầm dữ liệu hiện có.'],
], [1.8,3.1,13.9])

page_break()
h('4. TIÊU CHÍ NGHIỆM THU VÀ PHẠM VI KHÔNG THỰC HIỆN',1)
h('4.1 Tiêu chí nghiệm thu cốt lõi',2)
for item in [
'Người dùng đăng ký, đăng nhập thành công và không thể xem dữ liệu tài chính của tài khoản khác.',
'Khi thêm, sửa hoặc xóa giao dịch thu/chi, số dư tài khoản, báo cáo và ngân sách liên quan được tính lại đúng.',
'Chuyển tiền giữa hai tài khoản cập nhật đồng thời hai số dư và không làm thay đổi tổng thu, tổng chi.',
'Ngân sách hiển thị đúng số đã chi, phần trăm sử dụng và cảnh báo theo ngưỡng đã thiết lập.',
'Báo cáo thay đổi theo khoảng thời gian và danh mục đã chọn; dữ liệu hiển thị nhất quán với danh sách giao dịch.',
'AI Chat không trả lời dựa trên dữ liệu của người dùng khác, nêu giới hạn khi dữ liệu không đủ và không cam kết dự đoán chính xác tuyệt đối.',
]: bullet(item)
h('4.2 Phạm vi không thực hiện',2)
for item in [
'Không thực hiện chuyển tiền, thanh toán hoặc nạp/rút tiền thật qua ngân hàng, ví điện tử hay bên thứ ba.',
'Không kết nối API ngân hàng, ví điện tử hoặc tổ chức tài chính để tự động đồng bộ giao dịch.',
'Không quản lý số dư thực tế ở ngân hàng và không cung cấp dịch vụ đầu tư, chứng khoán, tiền điện tử, ngoại hối.',
'Không thay thế tư vấn tài chính chuyên nghiệp; phân tích và đề xuất của AI chỉ dùng để tham khảo.',
'Không huấn luyện mô hình AI chuyên biệt từ đầu, không triển khai quy mô nền tảng thương mại lớn, và không ưu tiên phiên bản Web/Mobile trong phạm vi đồ án.',
]: bullet(item)

doc.add_paragraph()
end=doc.add_paragraph(); end.alignment=WD_ALIGN_PARAGRAPH.CENTER; rr=end.add_run('KẾT THÚC TÀI LIỆU'); rr.bold=True

# Footer page number placeholder field
for section in doc.sections:
    fp=section.footer.paragraphs[0]; fp.alignment=WD_ALIGN_PARAGRAPH.CENTER
    fp.add_run('Trang ')
    fld=OxmlElement('w:fldSimple'); fld.set(qn('w:instr'),'PAGE'); fp._p.append(fld)

doc.save(OUT)
print(OUT)
