using System;
using System.Drawing;
using System.Windows.Forms;

namespace TextEditor
{
    public partial class Form1 : Form
    {
        private MenuStrip editorMenuStrip;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem newMenuItem;
        private ToolStripMenuItem openMenuItem;
        private ToolStripMenuItem saveMenuItem;
        private ToolStripMenuItem saveAsMenuItem;
        private ToolStripMenuItem exitMenuItem;
        private TextBox editorTextBox;
        private StatusStrip editorStatusStrip;
        private ToolStripStatusLabel editorStatusLabel;

        private string currentFilePath;
        private IFileFactory currentFactory;

        public Form1()
        {
            InitializeComponent();
            SetupEditorUI();
        }

        private void SetupEditorUI()
        {
            Text = "Text Editor";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;

            editorMenuStrip = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem("File");
            newMenuItem = new ToolStripMenuItem("New");
            openMenuItem = new ToolStripMenuItem("Open");
            saveMenuItem = new ToolStripMenuItem("Save");
            saveAsMenuItem = new ToolStripMenuItem("Save As");
            exitMenuItem = new ToolStripMenuItem("Exit");

            newMenuItem.Click += NewMenuItem_Click;
            openMenuItem.Click += OpenMenuItem_Click;
            saveMenuItem.Click += SaveMenuItem_Click;
            saveAsMenuItem.Click += SaveAsMenuItem_Click;
            exitMenuItem.Click += ExitMenuItem_Click;

            fileMenuItem.DropDownItems.Add(newMenuItem);
            fileMenuItem.DropDownItems.Add(openMenuItem);
            fileMenuItem.DropDownItems.Add(saveMenuItem);
            fileMenuItem.DropDownItems.Add(saveAsMenuItem);
            fileMenuItem.DropDownItems.Add(new ToolStripSeparator());
            fileMenuItem.DropDownItems.Add(exitMenuItem);
            editorMenuStrip.Items.Add(fileMenuItem);

            editorTextBox = new TextBox
            {
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 11f)
            };

            editorStatusStrip = new StatusStrip();
            editorStatusLabel = new ToolStripStatusLabel("Ready");
            editorStatusStrip.Items.Add(editorStatusLabel);

            Controls.Add(editorTextBox);
            Controls.Add(editorStatusStrip);
            Controls.Add(editorMenuStrip);
            MainMenuStrip = editorMenuStrip;
        }

        private void NewMenuItem_Click(object sender, EventArgs e)
        {
            editorTextBox.Clear();
            currentFilePath = null;
            currentFactory = null;
            UpdateStatus("New document");
        }

        private void OpenMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Supported Files|*.txt;*.html;*.htm;*.bin|Text Files (*.txt)|*.txt|HTML Files (*.html;*.htm)|*.html;*.htm|Binary Files (*.bin)|*.bin";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        IFileFactory factory = FileFactoryProvider.GetFactory(dialog.FileName);
                        IFileLoader loader = factory.CreateLoader();
                        string content = loader.Load(dialog.FileName);

                        editorTextBox.Text = content;
                        currentFilePath = dialog.FileName;
                        currentFactory = factory;

                        UpdateStatus($"Opened: {dialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(currentFilePath) && currentFactory != null)
            {
                try
                {
                    IFileSaver saver = currentFactory.CreateSaver();
                    saver.Save(currentFilePath, editorTextBox.Text);
                    UpdateStatus($"Saved: {currentFilePath}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                SaveAsMenuItem_Click(sender, e);
            }
        }

        private void SaveAsMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text Files (*.txt)|*.txt|HTML Files (*.html)|*.html|Binary Files (*.bin)|*.bin";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        IFileFactory factory = FileFactoryProvider.GetFactory(dialog.FileName);
                        IFileSaver saver = factory.CreateSaver();
                        saver.Save(dialog.FileName, editorTextBox.Text);

                        currentFilePath = dialog.FileName;
                        currentFactory = factory;
                        UpdateStatus($"Saved: {dialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UpdateStatus(string message)
        {
            if (editorStatusLabel != null)
            {
                editorStatusLabel.Text = message;
            }
        }
    }
}