using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB11;

public partial class Form1 : Form
{
    private ListBox listNotes;
    private TextBox textNote;
    private Label labelStatus;
    private Dictionary<string, string> notesData = new Dictionary<string, string>();

    public Form1()
    {
        InitializeComponent();

        this.Text = "Мои заметки";
        this.Size = new Size(760, 500);
        this.MinimumSize = new Size(550, 380);
        this.StartPosition = FormStartPosition.CenterScreen;

        Panel panelTop = new Panel();
        panelTop.Height = 55;
        panelTop.Dock = DockStyle.Top;
        panelTop.BackColor = Color.LightSteelBlue;
        panelTop.Padding = new Padding(10);

        Label labelTitle = new Label();
        labelTitle.Text = "МОИ ЗАМЕТКИ";
        labelTitle.Dock = DockStyle.Fill;
        labelTitle.TextAlign = ContentAlignment.MiddleCenter;
        labelTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        panelTop.Controls.Add(labelTitle);

        Panel panelStatus = new Panel();
        panelStatus.Height = 30;
        panelStatus.Dock = DockStyle.Bottom;
        panelStatus.BackColor = Color.Gainsboro;
        panelStatus.Padding = new Padding(10, 0, 10, 0);

        labelStatus = new Label();
        labelStatus.Text = "Готово";
        labelStatus.Dock = DockStyle.Fill;
        labelStatus.TextAlign = ContentAlignment.MiddleLeft;
        panelStatus.Controls.Add(labelStatus);

        SplitContainer split = new SplitContainer();
        split.Dock = DockStyle.Fill;
        split.SplitterDistance = 200;
        split.Panel1MinSize = 120;
        split.Panel2MinSize = 250;

        split.Panel1.Padding = new Padding(10);
        Label labelList = new Label();
        labelList.Text = "Список заметок";
        labelList.Dock = DockStyle.Top;
        labelList.Height = 25;
        labelList.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        listNotes = new ListBox();
        listNotes.Dock = DockStyle.Fill;
        listNotes.Font = new Font("Segoe UI", 10);
        listNotes.Items.Add("Покупки");
        listNotes.Items.Add("Учёба");
        listNotes.Items.Add("Идеи");

        notesData["Покупки"] = "Молоко, хлеб, яблоки";
        notesData["Учёба"] = "Подготовиться к лабораторной работе № 11";
        notesData["Идеи"] = "Сделать удобное приложение для заметок";

        listNotes.SelectedIndexChanged += ListNotes_SelectedIndexChanged;

        split.Panel1.Controls.Add(listNotes);
        split.Panel1.Controls.Add(labelList);

        split.Panel2.Padding = new Padding(10);
        TabControl tabControl = new TabControl();
        tabControl.Dock = DockStyle.Fill;

        TabPage tabNotes = new TabPage("Заметки");
        tabNotes.Padding = new Padding(10);

        GroupBox groupEditor = new GroupBox();
        groupEditor.Text = "Текст заметки";
        groupEditor.Dock = DockStyle.Fill;
        groupEditor.Padding = new Padding(10);

        textNote = new TextBox();
        textNote.Multiline = true;
        textNote.ScrollBars = ScrollBars.Vertical;
        textNote.Dock = DockStyle.Fill;
        textNote.Font = new Font("Segoe UI", 10);
        groupEditor.Controls.Add(textNote);

        FlowLayoutPanel flowButtons = new FlowLayoutPanel();
        flowButtons.Dock = DockStyle.Bottom;
        flowButtons.Height = 45;
        flowButtons.Padding = new Padding(0, 8, 0, 0);
        flowButtons.FlowDirection = FlowDirection.LeftToRight;

        Button btnSave = new Button();
        btnSave.Text = "Сохранить";
        btnSave.Size = new Size(100, 30);
        btnSave.Margin = new Padding(0, 0, 10, 0);
        btnSave.Click += BtnSave_Click;

        Button btnClear = new Button();
        btnClear.Text = "Очистить";
        btnClear.Size = new Size(100, 30);
        btnClear.Margin = new Padding(0);
        btnClear.Click += BtnClear_Click;

        flowButtons.Controls.Add(btnSave);
        flowButtons.Controls.Add(btnClear);

        tabNotes.Controls.Add(groupEditor);
        tabNotes.Controls.Add(flowButtons);

        TabPage tabAbout = new TabPage("О программе");
        tabAbout.Padding = new Padding(15);

        Label labelAbout = new Label();
        labelAbout.Text = "Приложение «Мои заметки»\n\n" +
                           "Лабораторная работа № 11\n" +
                           "Контейнеры Windows Forms и размещение элементов управления\n\n" +
                           "Разработчик: Чаровская Анастасия";
        labelAbout.Dock = DockStyle.Fill;
        labelAbout.Font = new Font("Segoe UI", 10);
        tabAbout.Controls.Add(labelAbout);

        tabControl.TabPages.Add(tabNotes);
        tabControl.TabPages.Add(tabAbout);

        split.Panel2.Controls.Add(tabControl);

        this.Controls.Add(split);
        this.Controls.Add(panelStatus);
        this.Controls.Add(panelTop);

        listNotes.SelectedIndex = 0;
        labelStatus.Text = "Готово";
    }

    private void ListNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listNotes.SelectedItem is string key && notesData.TryGetValue(key, out string? text))
        {
            textNote.Text = text;
            labelStatus.Text = "Выбрана заметка: " + key;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (listNotes.SelectedItem is string key)
        {
            notesData[key] = textNote.Text;
        }
        labelStatus.Text = "Заметка сохранена";
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        textNote.Clear();
        labelStatus.Text = "Поле очищено";
    }
}
