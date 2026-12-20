// DriveView.cs, File Manager (Tomka), Franke Research, Dortmund, Germany (DE), 2026.10.28

using System.Diagnostics;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FileManager;

/// <summary>
/// Shows the folders of the local drives as a TreeView and the content of a selected folder as a ListView.
/// </summary>
public class DriveView : UserControl
{
	private Label titleBar;
	private SplitContainer splitContainer;
	private TreeView treeView;
	private ListView listView;

	#region Standard functions

	public DriveView()
	{
		string computerName=Environment.MachineName.ToLower();
		//computerName=Dns.GetHostName();
		titleBar = new Label()
		{
			Text = /*"Laufwerk A: "+*/computerName,
			Location = new Point(20, 5)
		};
		this.BackColor = Color.Blue;
		this.Dock = DockStyle.Fill;
        this.Padding = new Padding()
		{
			All = 15
		};
        splitContainer = new SplitContainer();
		treeView = new TreeView();
		listView = new ListView();

		splitContainer.Dock = DockStyle.Fill;
		Debug.WriteLine("treeView " + treeView.Dock);
		treeView.Dock = DockStyle.Fill;
		listView.Dock = DockStyle.Fill;
        splitContainer.Panel1.Controls.Add(treeView);
		splitContainer.Panel2.Controls.Add(listView);
		// Controls.Add(titleBar);
		Controls.Add(splitContainer);
		LoadDriveData();
		//treeView.GotFocus += (s, e) => treeView.SelectedNode = null;
		treeView.AfterSelect += TreeView_AfterSelect;
		treeView.AfterExpand += TreeView_AfterExpand;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		listView.View = View.Details;
		listView.Dock = DockStyle.Fill;
		listView.Columns.Clear();
		listView.Columns.Add("Name", -2);
		listView.Columns.Add("Modified", 100);
		listView.Columns.Add("Attributes", -2);
		listView.Columns.Add("Size", 100);
		Debug.WriteLine("Columns.Width: "+listView.Columns[0].Width+" "+listView.Items.Count);
	}

	/// <summary>
	/// Intercepting the behavior of the Tab key.
	/// </summary>
	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		Debug.WriteLine("DriveView.ProcessCmdKey()");
		if (keyData == Keys.Tab)
		{
			var tomka = this.ActiveControl;
			Debug.WriteLine("DriveView.ProcessCmdKey(): Tab was pressed. "+tomka);
			if (splitContainer.Panel1.ContainsFocus)
			{
				//listView.Select();
				ActiveControl = listView;
			}
			else
			{
				//treeView.Focus();
				ActiveControl = treeView;
			}
			return true;
		}
		if (keyData == (Keys.Shift | Keys.Tab))
		{
			Debug.Write("AC: "+ActiveControl+", ");
			return true;
		}
		if (keyData == (Keys.Control | Keys.Q))
		{
			Debug.WriteLine("Ctrl + Q " + splitContainer.Panel1.TabIndex + " " + splitContainer.Panel2.TabIndex);
			splitContainer.TabStop = false;
			splitContainer.Select();
			this.ActiveControl = splitContainer;
			//splitContainer.IsSplitterFixed = splitContainer.IsSplitterFixed ? false : true;
			/* Control internalSplitterControl = null;
			FieldInfo field = typeof(SplitContainer).GetField("splitter", BindingFlags.NonPublic | BindingFlags.Instance);
			if (field != null)
			{
				internalSplitterControl = (Control)field.GetValue(splitContainer);
			}
			internalSplitterControl.Focus();*/
			return true;
		}
		//return true;
		return base.ProcessCmdKey(ref msg, keyData);
	}

	private void TreeView_AfterSelect(object? sender, TreeViewEventArgs e)
	{
		string path = treeView.SelectedNode!.FullPath;
		string[] files = FileManager.fileManagerService.GetFiles(path);
		Debug.WriteLine("AfterSelect: " + path);
		UpdateListView();
	}

	private void TreeView_AfterExpand(object? sender, TreeViewEventArgs e)
	{
		if (e?.Node == null) // might be null under rare conditions
			return;
		Debug.WriteLine("AfterExpand: " + e.Node?.FullPath);
		foreach (TreeNode tn in e.Node!.Nodes)
		{
			GetSubDirectories(tn.FullPath, tn.Nodes);
		}
	}

	#endregion

	#region Custom functions

	/// <summary>
	/// Load or reload the folders of the local drives into the TreeView.
	/// </summary>
	public void LoadDriveData()
	{
		Cursor.Current = Cursors.WaitCursor;
		treeView.BeginUpdate();
		treeView.Nodes.Clear();
		DriveInfo[] allDrives = FileManager.fileManagerService.GetDrives();
		foreach (DriveInfo di in allDrives)
			treeView.Nodes.Add(di.Name.TrimEnd('\\')); // remove backslash at the end of e.g. C:\
		foreach (TreeNode tn in treeView.Nodes)
		{
			DirectoryInfo dir = new DirectoryInfo(tn.FullPath+"\\");
			Debug.WriteLine($"LoadDriveData(): {dir.Name}, {tn.FullPath}");
			GetSubDirectories(tn.FullPath+"\\", tn.Nodes);
			//FileManager.fileManagerService.GetSubDirectories(dir);
		}
		treeView.Nodes.Add("Tamara Test");
		treeView.Nodes.Add("Tamara Test2");
		TreeNode tn1=treeView.Nodes[treeView.Nodes.Count - 1].Nodes.Add("Tomka");
		treeView.EndUpdate();
		Cursor.Current = Cursors.Default;
		Debug.WriteLine("tn1.Text: "+tn1.Text+", "+tn1.FullPath+".");
	}

	/// <summary>
	/// Get the subdirectories of a folder by using the service module.
	/// </summary>
	/// <param name="path">Full path of directory as string.</param>
	/// <param name="tnc">Pass as function parameter because TreeNode.Nodes is read-only.</param>
	protected void GetSubDirectories(string path, TreeNodeCollection tnc)
	{
		List<string> subdirs = FileManager.fileManagerService.GetSubDirectories(path);
		tnc.Clear();
		foreach (string str in subdirs)
		{
			TreeNode tn = tnc.Add(str);
		}
/*		if (dir.Attributes.HasFlag(FileAttributes.ReadOnly))
		{
			tn.ForeColor = Color.Red;
			Debug.WriteLine("Attributes.HasFlag(): ReadOnly");
		}*/
	}

	public string SelectedFolder
	{
		get { return treeView.SelectedNode!.FullPath; }
	}

	protected void UpdateListView()
	{
		listView.BeginUpdate();
		Cursor.Current = Cursors.WaitCursor;
		// List<FileInfo> files = FileManager.fileManagerService.GetFiles(SelectedFolder);
		//ListViewItem lvi = new ListViewItem("Berlin.txt");
		//listView.Items.Add(lvi);
		ListViewItem lvi = new ListViewItem("Paderborn");
		lvi.SubItems.Add("120 KB");
		lvi.SubItems.Add("rwxr--r--");
		listView.Items.Add(lvi);
		Debug.WriteLine("Items.Count: " + listView.Items.Count);
		Cursor.Current = Cursors.Default;
		listView.EndUpdate();
	}

	#endregion
}
