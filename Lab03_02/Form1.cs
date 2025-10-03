using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        private string _currentFilePath = null;
        public Form1()
        {
            InitializeComponent();

        }
        private void FontUi_Changed(object sender, EventArgs e)
        {
            // Lấy font/cỡ hiện tại của selection (hoặc font chung nếu selection null)
            var current = richTextBox1.SelectionFont ?? richTextBox1.Font;

            // Lấy family mới (nếu có chọn)
            string family = toolStripComboBox1.SelectedItem?.ToString() ?? current.FontFamily.Name;

            // Lấy size mới (nếu có chọn)
            float size = current.Size;
            var sizeObj = toolStripComboBox2.SelectedItem;
            if (sizeObj != null)
            {
                // Items là int, nhưng phòng trường hợp là string
                if (sizeObj is int i) size = i;
                else
                {
                    var txt = sizeObj.ToString();
                    if (float.TryParse(txt, NumberStyles.Float, CultureInfo.CurrentCulture, out var parsed) && parsed > 0)
                        size = parsed;
                }
            }

            var style = current.Style;

            try
            {
                richTextBox1.SelectionFont = new Font(family, size, style);
            }
            catch (ArgumentException)
            {
                // Phòng khi font không hỗ trợ style đó
                richTextBox1.SelectionFont = new Font(family, size, FontStyle.Regular);
            }

            richTextBox1.Focus();
        }


        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var fontDialog = new FontDialog())
            {
                fontDialog.ShowColor = true;
                fontDialog.ShowEffects = true;   // OK là đủ, không cần Apply/Help
                fontDialog.ShowApply = false;
                fontDialog.ShowHelp = false;

                // Gợi ý font/color hiện tại theo vùng chọn (nếu null thì lấy font chung)
                var baseFont = richTextBox1.SelectionFont ?? richTextBox1.Font;
                fontDialog.Font = baseFont;
                fontDialog.Color = richTextBox1.SelectionColor;

                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    // Đổi CHỈ vùng chọn, giữ style đúng từ dialog
                    richTextBox1.SelectionFont = fontDialog.Font;
                    richTextBox1.SelectionColor = fontDialog.Color;
                    richTextBox1.Focus();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolStripComboBox1.DropDownStyle = ComboBoxStyle.DropDownList; // font name
            toolStripComboBox2.DropDownStyle = ComboBoxStyle.DropDownList; // font size

            // Đổ danh sách font
            foreach (FontFamily font in new InstalledFontCollection().Families)
                toolStripComboBox1.Items.Add(font.Name);

            // Đổ kích cỡ
            var sizes = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
                toolStripComboBox2.Items.Add(s);

            // Chọn mặc định SAU KHI có items
            toolStripComboBox1.SelectedItem = toolStripComboBox1.Items.Contains("Tahoma") ? "Tahoma" : richTextBox1.Font.FontFamily.Name;
            toolStripComboBox2.SelectedItem = 14;

            // Bắt sự kiện thay đổi lựa chọn
            toolStripComboBox1.SelectedIndexChanged += FontUi_Changed;
            toolStripComboBox2.SelectedIndexChanged += FontUi_Changed;

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            //không cho nhập liệu trực tiếp
            toolStripComboBox1.DroppedDown = true;
            // chỉnh font chữ cho richTextBox1
            if (toolStripComboBox1.SelectedItem != null)
            {
                string fontName = toolStripComboBox1.SelectedItem.ToString();
                float fontSize = richTextBox1.Font.Size;
                if (toolStripComboBox2.SelectedItem != null)
                {
                    fontSize = float.Parse(toolStripComboBox2.SelectedItem.ToString());
                }
                richTextBox1.Font = new Font(fontName, fontSize);
            }
        }

        private void tạoVănToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            toolStripComboBox1.Text = "Tahoma";
            toolStripComboBox2.Text = "14";
            _currentFilePath = null;
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Filter = "Rich Text File|*.rtf|Text File|*.txt";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = openFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        richTextBox1.LoadFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }
                    else if (Path.GetExtension(selectedFileName).Equals(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        richTextBox1.LoadFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }
                    _currentFilePath = selectedFileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14f);
            toolStripComboBox1.SelectedItem = toolStripComboBox1.Items.Contains("Tahoma") ? "Tahoma" : richTextBox1.Font.FontFamily.Name;
            toolStripComboBox2.SelectedItem = 14;
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            //in đậm
            var currentFont = richTextBox1.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newFontStyle;
                if (currentFont.Bold)
                {
                    newFontStyle = currentFont.Style & ~FontStyle.Bold; // bỏ in đậm
                }
                else
                {
                    newFontStyle = currentFont.Style | FontStyle.Bold; // thêm in đậm
                }
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            // in nghiêng
            var currentFont = richTextBox1.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newFontStyle;
                if (currentFont.Italic)
                {
                    newFontStyle = currentFont.Style & ~FontStyle.Italic; // bỏ in nghiêng
                }
                else
                {
                    newFontStyle = currentFont.Style | FontStyle.Italic; // thêm in nghiêng
                }
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            //gạch chân
            var currentFont = richTextBox1.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newFontStyle;
                if (currentFont.Underline)
                {
                    newFontStyle = currentFont.Style & ~FontStyle.Underline; // bỏ gạch chân
                }
                else
                {
                    newFontStyle = currentFont.Style | FontStyle.Underline; // thêm gạch chân
                }
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
            }
        }

        private void lưuVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Rich Text File|*.rtf|Text File|*.txt";
                    sfd.AddExtension = true;
                    sfd.OverwritePrompt = true;
                    sfd.RestoreDirectory = true;
                    sfd.FileName = "Untitled.rtf"; // gợi ý mặc định

                    if (sfd.ShowDialog() == DialogResult.OK)
                        _currentFilePath = sfd.FileName;
                    else
                        return; // người dùng bấm Cancel
                }
            }

            // Đến đây chắc chắn đã có _currentFilePath -> Lưu đè
            try
            {
                string ext = Path.GetExtension(_currentFilePath).ToLowerInvariant();
                var streamType = (ext == ".txt")
                    ? RichTextBoxStreamType.UnicodePlainText   // để giữ tiếng Việt chuẩn
                    : RichTextBoxStreamType.RichText;

                richTextBox1.SaveFile(_currentFilePath, streamType);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo",
                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                // (tuỳ chọn) cập nhật tiêu đề form:
                // this.Text = $"Trình soạn thảo - {Path.GetFileName(_currentFilePath)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Rich Text File (*.rtf)|*.rtf";
                    sfd.DefaultExt = "rtf";
                    sfd.AddExtension = true;
                    sfd.OverwritePrompt = true;
                    sfd.RestoreDirectory = true;
                    sfd.FileName = "Untitled.rtf"; // gợi ý tên

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Lưu dạng RTF như yêu cầu
                        richTextBox1.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                        _currentFilePath = sfd.FileName; // từ giờ trở đi coi như "đã mở trước đó"
                                                         // Theo yêu cầu 2.4: phần "thông báo" chỉ nêu cho case đã mở trước đó, nên không hiện message ở đây.
                    }
                }
                return;
            }

            // Trường hợp 2: Văn bản đã được mở trước đó -> lưu đè + thông báo thành công
            try
            {
                // Lưu đúng theo đuôi hiện tại (nếu là .rtf sẽ giữ RTF; nếu .txt thì lưu plaintext Unicode)
                string ext = Path.GetExtension(_currentFilePath).ToLowerInvariant();
                var type = (ext == ".rtf") ? RichTextBoxStreamType.RichText : RichTextBoxStreamType.UnicodePlainText;

                richTextBox1.SaveFile(_currentFilePath, type);

                MessageBox.Show("Lưu văn bản thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

