using System.Diagnostics;

namespace GameMirrorBotTest
{
    public partial class Form1 : Form
    {
        readonly List<Process> clients = new();
        int nextId = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog();
            dlg.Filter = "可执行文件|*.exe";
            if (dlg.ShowDialog() == DialogResult.OK)
                exePath.Text = dlg.FileName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var path = exePath.Text.Trim();
            if (path.Length == 0)
            {
                MessageBox.Show("请先选择 EXE 路径");
                return;
            }
            if (!File.Exists(path))
            {
                MessageBox.Show("文件不存在");
                return;
            }

            int count = (int)numCount.Value;

            for (int i = 0; i < count; i++)
            {
                var psi = new ProcessStartInfo(path)
                {
                    Arguments = $"-batchmode -nographics -logFile client_{nextId}.log",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false,
                };

                var p = Process.Start(psi);
                if (p == null) continue;

                clients.Add(p);
                var item = new ListViewItem(nextId.ToString());
                item.SubItems.Add(p.Id.ToString());
                item.SubItems.Add("运行中");
                clientList.Items.Add(item);
                nextId++;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (clientList.SelectedIndices.Count == 0)
            {
                MessageBox.Show("请先在列表中选中要移除的客户端");
                return;
            }

            // 从后往前删，避免索引变化
            var indices = clientList.SelectedIndices.Cast<int>().OrderByDescending(i => i).ToArray();
            foreach (var idx in indices)
                KillClient(idx);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (clients.Count == 0) return;

            // 从后往前删，避免索引变化
            for (int i = clients.Count - 1; i >= 0; i--)
                KillClient(i);
        }

        void KillClient(int idx)
        {
            var p = clients[idx];

            if (!p.HasExited)
            {
                p.Kill();
                p.WaitForExit(3000);
            }

            p.Dispose();
            clients.RemoveAt(idx);
            clientList.Items.RemoveAt(idx);

            // 重排序号
            for (int i = 0; i < clientList.Items.Count; i++)
                clientList.Items[i].Text = (i + 1).ToString();
        }
    }
}
