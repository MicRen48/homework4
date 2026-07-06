/*
MIT License

Copyright (c) 2026 Sarayut Chaisuriya

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.
 
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

Note on dataset:
The included MalwareBazaar sample CSV has been modified:
- Limited to first 500 rows
- Header format adjusted for teaching purposes
See README.md for full details.
*/
using System;
using System.IO;
using System.Windows.Forms;

namespace FileProcessing
{
	public partial class frmTextView : Form
	{
		/// <summary>
		/// Initializes a new instance of the frmTextView class.
		/// </summary>
		public frmTextView()
		{
			InitializeComponent();
		}
		/// <summary>
		/// Handles the Click event of the Read button by loading the contents of the specified file into the display area.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The event data.</param>
		private void btRead_Click(object sender, EventArgs e)
		{			
            string content = File.ReadAllText(tbFileName.Text);
            rtbShow.Text = content;
		}
        /// <summary>
        /// Handles the Click event of the btReadCSV button, reading CSV data from the specified file and populating the
        /// DataGridView with its contents.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
		private void btReadCSV_Click(object sender, EventArgs e)
        {
            // 1. ล้างข้อมูลและคอลัมน์เก่าในตารางก่อนทุกครั้งที่กดโหลดใหม่
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();

            // 2. ดึงค่าและแปลงค่าจาก TextBox ที่คุณสร้างไว้ (ถ้าว่างให้ใส่ค่า Default)
            int startRow = string.IsNullOrWhiteSpace(tbStartRow.Text) ? 1 : int.Parse(tbStartRow.Text);
            int endRow = string.IsNullOrWhiteSpace(tbEndRow.Text) ? int.MaxValue : int.Parse(tbEndRow.Text);
            string filterText = tbFilterType.Text.Trim().ToLower();

            // 3. [Error Case Validation] ตรวจสอบเงื่อนไขข้อผิดพลาดขอบเขตข้อมูล
            if (endRow < startRow)
            {
                MessageBox.Show("Error: End Row (n) ต้องมากกว่าหรือเท่ากับ Start Row (m)!", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (StreamReader srReader = new StreamReader(tbFileName.Text))
            {
                string strLine;
                bool bHeaderRead = false;
                int dataRowIndex = 0; // ตัวนับจำนวนแถวข้อมูลจริง

                // ลูปอ่านไฟล์ทีละบรรทัด (กินแรมน้อยมาก ไม่ crash แน่นอน)
                while ((strLine = srReader.ReadLine()) != null)
                {
                    string[] strHeaders_arr = null;

                    if (strLine.StartsWith("#"))
                    {
                        if (strLine.Length > 8 && strLine.Substring(0, 8).Equals("#HEADER"))
                        {
                            strHeaders_arr = strLine.Substring(8).Split(',');
                        }
                        continue;
                    }

                    string[] strValues_arr = strLine.Split(',');

                    if (!bHeaderRead)
                    {
                        foreach (string strHeader in strValues_arr)
                        {
                            if (strHeaders_arr == null)
                                dgvData.Columns.Add(strHeader.Trim(), strHeader.Trim());
                            else
                                dgvData.Columns.Add(strHeader.Trim(), strHeaders_arr[dgvData.Columns.Count].Trim());
                        }
                        bHeaderRead = true;
                    }
                    else
                    {
                        // 4. [Filtering] ตรวจสอบว่าบรรทัดนี้มีประเภทไฟล์ที่ต้องการกรองหรือไม่
                        bool isMatch = true;
                        if (!string.IsNullOrEmpty(filterText))
                        {
                            isMatch = strLine.ToLower().Contains(filterText);
                        }

                        if (isMatch)
                        {
                            dataRowIndex++; // นับแถวเฉพาะแถวที่ผ่านตัวกรอง

                            // 5. [Partial Loading] ตรวจสอบว่าอยู่ในช่วง m ถึง n ที่ต้องการหรือไม่
                            if (dataRowIndex >= startRow && dataRowIndex <= endRow)
                            {
                                dgvData.Rows.Add(strValues_arr);
                            }

                            // 🔥 [Optimization] ถ้าโหลดข้อมูลมาจนเกินค่า n แล้ว ให้สั่งหยุดอ่านไฟล์ทันที!
                            if (dataRowIndex > endRow)
                            {
                                break;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the Browse button, allowing the user to select a file.
        /// </summary>
        private void btBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    tbFileName.Text = ofd.FileName;
                }
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void tbStartRow_TextChanged(object sender, EventArgs e)
        {

        }
    }   // End of frmTextView class
}       // End of namespace FileProcessing
