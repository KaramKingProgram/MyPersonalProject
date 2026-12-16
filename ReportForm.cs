using MyBuisnessLayer;
using System;
using System.Data;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace MyPersonalApp
{
    public partial class ReportForm : Form
    {
        private string PersonName;

        public ReportForm(string PersonName)
        {
            InitializeComponent();
            this.PersonName = PersonName;
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            DataTable dtReport = clsIncomes.GetReportPerson(PersonName);
            if (dtReport != null)
            {
                dgvReport.DataSource = dtReport;
            }
        }


        private void ExportTableToWord(DataTable dt, string fileName = null)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لتصديرها!", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Word.Application wordApp = null;
            Word.Document doc = null;

            try
            {
                wordApp = new Word.Application();
                wordApp.Visible = false; 

                doc = wordApp.Documents.Add();

                // ─── إضافة عنوان التقرير ───
                Word.Paragraph titlePara = doc.Paragraphs.Add();
                titlePara.Range.Text = $"تقرير الدخل - {PersonName}";
                titlePara.Range.Font.Size = 18;
                titlePara.Range.Font.Bold = 1;
                titlePara.Range.ParagraphFormat.Alignment =
                    Word.WdParagraphAlignment.wdAlignParagraphCenter;
                titlePara.Range.InsertParagraphAfter();

                // ─── إضافة تاريخ التقرير ───
                Word.Paragraph datePara = doc.Paragraphs.Add();
                datePara.Range.Text = $"تاريخ التقرير: {DateTime.Now:yyyy-MM-dd}";
                datePara.Range.Font.Size = 10;
                datePara.Range.InsertParagraphAfter();
                datePara.Range.InsertParagraphAfter(); // سطر فارغ

                // ─── إنشاء الجدول ───
                int rowCount = dt.Rows.Count + 1; 
                int colCount = dt.Columns.Count;

                Word.Range tableRange = doc.Bookmarks.Exists("\\endofdoc")
                    ? doc.Bookmarks["\\endofdoc"].Range
                    : doc.Content;

                Word.Table wordTable = doc.Tables.Add(tableRange, rowCount, colCount);
                wordTable.Borders.Enable = 1; // تفعيل الحدود (Borders)

                // ─── إضافة عناوين الأعمدة (Header) ───
                for (int col = 0; col < colCount; col++)
                {
                    Word.Cell headerCell = wordTable.Cell(1, col + 1);
                    headerCell.Range.Text = dt.Columns[col].ColumnName;
                    headerCell.Range.Font.Bold = 1;
                    headerCell.Shading.BackgroundPatternColor =
                        Word.WdColor.wdColorGray25; // تظليل رمادي للعناوين
                    headerCell.Range.ParagraphFormat.Alignment =
                        Word.WdParagraphAlignment.wdAlignParagraphCenter;
                }

                // ─── إضافة بيانات الصفوف ───
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    for (int col = 0; col < colCount; col++)
                    {
                        object cellValue = dt.Rows[row][col];
                        string cellText = (cellValue == DBNull.Value || cellValue == null)
                            ? ""
                            : cellValue.ToString();

                        Word.Cell dataCell = wordTable.Cell(row + 2, col + 1); // +2 لأن Row 1 للعناوين
                        dataCell.Range.Text = cellText;
                        dataCell.Range.ParagraphFormat.Alignment =
                            Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    }
                }

                // تعديل حجم الجدول تلقائياً حسب المحتوى
                wordTable.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitContent);

                // ─── حفظ الملف ───
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = $"Report_{PersonName}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                }

                string folderPath = @"C:\Temp\";
                if (!System.IO.Directory.Exists(folderPath))
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }

                string filePath = System.IO.Path.Combine(folderPath, fileName);
                doc.SaveAs2(filePath);

                MessageBox.Show($"تم حفظ التقرير بنجاح في:\n{filePath}", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء إنشاء ملف Word:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // ─── إغلاق Word بشكل صحيح ───
                if (doc != null)
                {
                    doc.Close();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                }

                if (wordApp != null)
                {
                    wordApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
                }
            }
        }

      

        private void btnExportToWord_Click_1(object sender, EventArgs e)
        {
DataTable dtReport = clsIncomes.GetReportPerson(PersonName);
            ExportTableToWord(dtReport);
        }
    }
}
