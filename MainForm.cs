using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab27_Variant1
{
    public class MainForm : Form
    {
        private TreeView tree;
        private ListView list;
        private TextBox filterBox, infoBox, previewBox;
        private PictureBox picture;

        public MainForm()
        {
            Text = "Лабораторна робота 27. Файлова система";
            Width = 1000;
            Height = 650;
            tree = new TreeView();
            tree.SetBounds(10, 40, 260, 560);
            tree.AfterSelect += Tree_AfterSelect;
            list = new ListView();
            list.View = View.Details;
            list.Columns.Add("Назва", 260);
            list.Columns.Add("Тип", 80);
            list.Columns.Add("Розмір", 90);
            list.SetBounds(280, 70, 430, 300);
            list.SelectedIndexChanged += List_SelectedIndexChanged;
            filterBox = new TextBox();
            filterBox.Text = "*.*";
            filterBox.SetBounds(280, 40, 160, 24);
            Button refresh = new Button();
            refresh.Text = "Оновити";
            refresh.SetBounds(450, 38, 100, 28);
            refresh.Click += delegate { LoadSelected(); };
            infoBox = new TextBox();
            infoBox.Multiline = true;
            infoBox.ScrollBars = ScrollBars.Vertical;
            infoBox.SetBounds(720, 40, 250, 220);
            previewBox = new TextBox();
            previewBox.Multiline = true;
            previewBox.ScrollBars = ScrollBars.Vertical;
            previewBox.SetBounds(280, 390, 430, 210);
            picture = new PictureBox();
            picture.BorderStyle = BorderStyle.FixedSingle;
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.SetBounds(720, 280, 250, 220);
            Controls.Add(tree); Controls.Add(list); Controls.Add(filterBox); Controls.Add(refresh); Controls.Add(infoBox); Controls.Add(previewBox); Controls.Add(picture);
            LoadDrives();
        }

        private void LoadDrives()
        {
            tree.Nodes.Clear();
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive.Name;
                node.Nodes.Add("*");
                tree.Nodes.Add(node);
            }
        }

        private void Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "*")
            {
                e.Node.Nodes.Clear();
                try
                {
                    foreach (string dir in Directory.GetDirectories((string)e.Node.Tag))
                    {
                        TreeNode child = new TreeNode(Path.GetFileName(dir));
                        child.Tag = dir;
                        child.Nodes.Add("*");
                        e.Node.Nodes.Add(child);
                    }
                }
                catch { }
            }
            LoadSelected();
        }

        private void LoadSelected()
        {
            if (tree.SelectedNode == null) return;
            string path = (string)tree.SelectedNode.Tag;
            list.Items.Clear();
            try
            {
                foreach (string dir in Directory.GetDirectories(path))
                {
                    DirectoryInfo di = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(di.Name);
                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");
                    item.Tag = dir;
                    list.Items.Add(item);
                }
                foreach (string file in Directory.GetFiles(path, filterBox.Text))
                {
                    FileInfo fi = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fi.Name);
                    item.SubItems.Add("Файл");
                    item.SubItems.Add(fi.Length.ToString());
                    item.Tag = file;
                    list.Items.Add(item);
                }
                infoBox.Text = "Каталог: " + path + Environment.NewLine + "Об'єктів: " + list.Items.Count;
            }
            catch (Exception ex) { infoBox.Text = ex.Message; }
        }

        private void List_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (list.SelectedItems.Count == 0) return;
            string path = (string)list.SelectedItems[0].Tag;
            previewBox.Clear();
            if (picture.Image != null) { picture.Image.Dispose(); picture.Image = null; }
            if (Directory.Exists(path))
            {
                DirectoryInfo d = new DirectoryInfo(path);
                infoBox.Text = "Папка: " + d.FullName + Environment.NewLine + "Створено: " + d.CreationTime;
            }
            else
            {
                FileInfo f = new FileInfo(path);
                infoBox.Text = "Файл: " + f.FullName + Environment.NewLine + "Розмір: " + f.Length + Environment.NewLine + "Атрибути: " + f.Attributes;
                string ext = f.Extension.ToLower();
                if (ext == ".txt" || ext == ".cs" || ext == ".log") previewBox.Text = File.ReadAllText(path);
                if (ext == ".png" || ext == ".jpg" || ext == ".bmp") picture.Image = Image.FromFile(path);
            }
        }
    }
}