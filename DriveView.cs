using System;
using System.Diagnostics;
using System.Net;
using System.Security.Policy;

namespace FileManager
{
	/// <summary>
	/// Shows the folders of the local drives as a TreeView and the content of a selected folder as a ListView.
	/// </summary>
	public class DriveView : UserControl
	{
		private Label titleBar;
		private SplitContainer splitContainer;
		private TreeView treeView;
		private ListView listView;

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
			listView.Dock=DockStyle.Fill;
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
			listView.Columns.Add("Modification", 100);
			listView.Columns.Add("Size", 100);
			Debug.WriteLine("Columns.Width: "+listView.Columns[0].Width+" "+listView.Items.Count);
		}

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
				DirectoryInfo dir=new DirectoryInfo(tn.FullPath+"\\");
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

		private void TreeView_AfterSelect(object? sender, TreeViewEventArgs e)
		{
			string path = treeView.SelectedNode!.FullPath;
			string[] files = FileManager.fileManagerService.GetFiles(path);
			Debug.WriteLine("AfterSelect: " + path);
			UpdateListView();
		}

		private void TreeView_AfterExpand(object? sender, TreeViewEventArgs e)
		{
			Debug.WriteLine("AfterExpand: "+e.Node?.FullPath);
			foreach (TreeNode tn in e.Node.Nodes)
			{
				GetSubDirectories(tn.FullPath, tn.Nodes);
			}
		}

		/// <summary>
		/// Get the subdirectories of a folder by using the service module.
		/// </summary>
		/// <param name="path">Full path of directory as string.</param>
		/// <param name="tnc">Pass as function parameter because TreeNode.Nodes is read-only.</param>
		protected void GetSubDirectories(string path, TreeNodeCollection tnc)
		{
			List<string> sl = FileManager.fileManagerService.GetSubDirectories(new DirectoryInfo(path));
			tnc.Clear();
			foreach (string str in sl)
				tnc.Add(str);
		}

		protected void UpdateListView()
		{
			listView.BeginUpdate();
			Cursor.Current = Cursors.WaitCursor;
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
	}
}
