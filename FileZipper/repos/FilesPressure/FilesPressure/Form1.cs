using System.Text;

namespace FilesPressure
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private List<string> files = new List<string>();



        private void panel1_DragDrop(object sender, DragEventArgs e)
        {
            string[] droppedFiles = (string[])e.Data.GetData(DataFormats.FileDrop, false);

            foreach (var file in droppedFiles)
            {
                files.Add(file);
            }

            UpdateTargetText();
        }

        private void UpdateTargetText()
        {
            Target.Text = string.Join("\r\n", files);
        }

        
        private string saveDirectory = @"F:\デスクトップ\"; // デフォルト値
        private void panel1_DragEnter(object sender, DragEventArgs e)
        {
            // マウスポインター形状変更
            //
            // DragDropEffects
            //  Copy  :データがドロップ先にコピーされようとしている状態
            //  Move  :データがドロップ先に移動されようとしている状態
            //  Scroll:データによってドロップ先でスクロールが開始されようとしている状態、あるいは現在スクロール中である状態
            //  All   :上の3つを組み合わせたもの
            //  Link  :データのリンクがドロップ先に作成されようとしている状態
            //  None  :いかなるデータもドロップ先が受け付けようとしない状態

            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void start_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < files.Count; i++) // Changed 'Length' to 'Count'
            {
                string fileName = files[i];
                string zipName = Path.GetFileName(fileName) + ".zip";
                string zipPath = Path.Combine(saveDirectory, zipName);

                EncodingProvider provider = System.Text.CodePagesEncodingProvider.Instance;

                int counter = 1;
                string baseName = Path.GetFileName(fileName);
                while (File.Exists(zipPath))
                {
                    zipName = $"{baseName}{counter}.zip";
                    zipPath = Path.Combine(saveDirectory, zipName);
                    counter++;
                }

                System.IO.Compression.ZipFile.CreateFromDirectory(
                    fileName,
                    zipPath,
                    System.IO.Compression.CompressionLevel.Optimal,
                    false,
                    provider.GetEncoding("shift_jis")
                );

                Console.Write(fileName);
            }
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Fileset_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "保存先フォルダを選択してください";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    saveDirectory = dialog.SelectedPath;
                    FileTarget.Text = saveDirectory; // ここで表示を更新
                }
            }
        }


        private void FileTarget_TextChanged(object sender, EventArgs e)
        {

        }

        private void Target_TextChanged(object sender, EventArgs e)
        {

        }

        private void Delete_Click(object sender, EventArgs e)
        {
            // 選択されている行を取得
            int start = Target.SelectionStart;
            int lineIndex = Target.GetLineFromCharIndex(start);

            if (lineIndex >= 0 && lineIndex < files.Count)
            {
                files.RemoveAt(lineIndex);
                UpdateTargetText();
            }
        }
    }
}
