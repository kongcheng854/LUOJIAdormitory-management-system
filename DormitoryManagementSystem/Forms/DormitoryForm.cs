using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagementSystem.BLL;
using DormitoryManagementSystem.Models;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DormitoryManagementSystem.Forms
{
    public class DormitoryForm : Form
    {
        private TabControl tabControl;

        private DataGridView dgvBuildings;
        private TextBox txtBuildingNo;
        private TextBox txtBuildingName;
        private TextBox txtFloors;
        private TextBox txtArea;
        private ComboBox cmbBuildingStatus;
        private TextBox txtBuildingSearch;
        private int selectedBuildingId = 0;

        private DataGridView dgvRooms;
        private ComboBox cmbRoomBuilding;
        private TextBox txtRoomNo;
        private TextBox txtFloorNo;
        private TextBox txtCapacity;
        private ComboBox cmbRoomStatus;
        private TextBox txtRoomSearch;
        private int selectedRoomId = 0;

        private DataGridView dgvBeds;
        private ComboBox cmbBedRoom;
        private TextBox txtBedNo;
        private ComboBox cmbBedStatus;
        private TextBox txtBedSearch;
        private int selectedBedId = 0;

        private DataGridView dgvStatistics;

        public DormitoryForm()
        {
            Text = "宿舍信息管理";
            Width = 950;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            InitControls();
            LoadAllData();
        }

        private void InitControls()
        {
            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage tabBuilding = new TabPage("楼栋管理");
            TabPage tabRoom = new TabPage("房间管理");
            TabPage tabBed = new TabPage("床位管理与统计");

            InitBuildingTab(tabBuilding);
            InitRoomTab(tabRoom);
            InitBedTab(tabBed);

            tabControl.TabPages.Add(tabBuilding);
            tabControl.TabPages.Add(tabRoom);
            tabControl.TabPages.Add(tabBed);

            Controls.Add(tabControl);
        }

        private void InitBuildingTab(TabPage tab)
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 150;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "楼栋管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 180;

            Label lblNo = new Label();
            lblNo.Text = "楼栋编号：";
            lblNo.Left = 20;
            lblNo.Top = 60;
            lblNo.Width = 80;

            txtBuildingNo = new TextBox();
            txtBuildingNo.Left = 100;
            txtBuildingNo.Top = 56;
            txtBuildingNo.Width = 130;

            Label lblName = new Label();
            lblName.Text = "楼栋名称：";
            lblName.Left = 250;
            lblName.Top = 60;
            lblName.Width = 80;

            txtBuildingName = new TextBox();
            txtBuildingName.Left = 330;
            txtBuildingName.Top = 56;
            txtBuildingName.Width = 130;

            Label lblFloors = new Label();
            lblFloors.Text = "楼层数：";
            lblFloors.Left = 480;
            lblFloors.Top = 60;
            lblFloors.Width = 70;

            txtFloors = new TextBox();
            txtFloors.Left = 550;
            txtFloors.Top = 56;
            txtFloors.Width = 80;

            Label lblArea = new Label();
            lblArea.Text = "区域：";
            lblArea.Left = 20;
            lblArea.Top = 100;
            lblArea.Width = 80;

            txtArea = new TextBox();
            txtArea.Left = 100;
            txtArea.Top = 96;
            txtArea.Width = 130;

            Label lblStatus = new Label();
            lblStatus.Text = "状态：";
            lblStatus.Left = 250;
            lblStatus.Top = 100;
            lblStatus.Width = 80;

            cmbBuildingStatus = new ComboBox();
            cmbBuildingStatus.Left = 330;
            cmbBuildingStatus.Top = 96;
            cmbBuildingStatus.Width = 130;
            cmbBuildingStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBuildingStatus.Items.Add("启用");
            cmbBuildingStatus.Items.Add("停用");
            cmbBuildingStatus.SelectedIndex = 0;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 670;
            btnAdd.Top = 55;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAddBuilding_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 755;
            btnUpdate.Top = 55;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdateBuilding_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 670;
            btnDelete.Top = 95;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDeleteBuilding_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 755;
            btnClear.Top = 95;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClearBuilding_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblNo);
            inputPanel.Controls.Add(txtBuildingNo);
            inputPanel.Controls.Add(lblName);
            inputPanel.Controls.Add(txtBuildingName);
            inputPanel.Controls.Add(lblFloors);
            inputPanel.Controls.Add(txtFloors);
            inputPanel.Controls.Add(lblArea);
            inputPanel.Controls.Add(txtArea);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbBuildingStatus);
            inputPanel.Controls.Add(btnAdd);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
            inputPanel.Controls.Add(btnClear);

            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 45;
            searchPanel.BackColor = Color.WhiteSmoke;

            Label lblSearch = new Label();
            lblSearch.Text = "查询：";
            lblSearch.Left = 20;
            lblSearch.Top = 14;
            lblSearch.Width = 60;

            txtBuildingSearch = new TextBox();
            txtBuildingSearch.Left = 80;
            txtBuildingSearch.Top = 10;
            txtBuildingSearch.Width = 220;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 320;
            btnSearch.Top = 8;
            btnSearch.Width = 75;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearchBuilding_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 405;
            btnRefresh.Top = 8;
            btnRefresh.Width = 75;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefreshBuilding_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtBuildingSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvBuildings = new DataGridView();
            dgvBuildings.Dock = DockStyle.Fill;
            dgvBuildings.AllowUserToAddRows = false;
            dgvBuildings.ReadOnly = true;
            dgvBuildings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuildings.MultiSelect = false;
            dgvBuildings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBuildings.CellClick += DgvBuildings_CellClick;

            tab.Controls.Add(dgvBuildings);
            tab.Controls.Add(searchPanel);
            tab.Controls.Add(inputPanel);
        }

        private void InitRoomTab(TabPage tab)
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 150;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "房间管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 180;

            Label lblBuilding = new Label();
            lblBuilding.Text = "所属楼栋：";
            lblBuilding.Left = 20;
            lblBuilding.Top = 60;
            lblBuilding.Width = 80;

            cmbRoomBuilding = new ComboBox();
            cmbRoomBuilding.Left = 100;
            cmbRoomBuilding.Top = 56;
            cmbRoomBuilding.Width = 160;
            cmbRoomBuilding.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblRoomNo = new Label();
            lblRoomNo.Text = "房间号：";
            lblRoomNo.Left = 280;
            lblRoomNo.Top = 60;
            lblRoomNo.Width = 70;

            txtRoomNo = new TextBox();
            txtRoomNo.Left = 350;
            txtRoomNo.Top = 56;
            txtRoomNo.Width = 100;

            Label lblFloor = new Label();
            lblFloor.Text = "楼层：";
            lblFloor.Left = 470;
            lblFloor.Top = 60;
            lblFloor.Width = 60;

            txtFloorNo = new TextBox();
            txtFloorNo.Left = 530;
            txtFloorNo.Top = 56;
            txtFloorNo.Width = 80;

            Label lblCapacity = new Label();
            lblCapacity.Text = "容量：";
            lblCapacity.Left = 20;
            lblCapacity.Top = 100;
            lblCapacity.Width = 80;

            txtCapacity = new TextBox();
            txtCapacity.Left = 100;
            txtCapacity.Top = 96;
            txtCapacity.Width = 100;

            Label lblStatus = new Label();
            lblStatus.Text = "房间状态：";
            lblStatus.Left = 220;
            lblStatus.Top = 100;
            lblStatus.Width = 80;

            cmbRoomStatus = new ComboBox();
            cmbRoomStatus.Left = 300;
            cmbRoomStatus.Top = 96;
            cmbRoomStatus.Width = 150;
            cmbRoomStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomStatus.Items.Add("空房");
            cmbRoomStatus.Items.Add("已入住");
            cmbRoomStatus.Items.Add("维修中");
            cmbRoomStatus.Items.Add("禁用");
            cmbRoomStatus.SelectedIndex = 0;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 670;
            btnAdd.Top = 55;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAddRoom_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 755;
            btnUpdate.Top = 55;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdateRoom_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 670;
            btnDelete.Top = 95;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDeleteRoom_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 755;
            btnClear.Top = 95;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClearRoom_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblBuilding);
            inputPanel.Controls.Add(cmbRoomBuilding);
            inputPanel.Controls.Add(lblRoomNo);
            inputPanel.Controls.Add(txtRoomNo);
            inputPanel.Controls.Add(lblFloor);
            inputPanel.Controls.Add(txtFloorNo);
            inputPanel.Controls.Add(lblCapacity);
            inputPanel.Controls.Add(txtCapacity);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbRoomStatus);
            inputPanel.Controls.Add(btnAdd);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
            inputPanel.Controls.Add(btnClear);

            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 45;
            searchPanel.BackColor = Color.WhiteSmoke;

            Label lblSearch = new Label();
            lblSearch.Text = "查询：";
            lblSearch.Left = 20;
            lblSearch.Top = 14;
            lblSearch.Width = 60;

            txtRoomSearch = new TextBox();
            txtRoomSearch.Left = 80;
            txtRoomSearch.Top = 10;
            txtRoomSearch.Width = 220;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 320;
            btnSearch.Top = 8;
            btnSearch.Width = 75;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearchRoom_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 405;
            btnRefresh.Top = 8;
            btnRefresh.Width = 75;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefreshRoom_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtRoomSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);

            dgvRooms = new DataGridView();
            dgvRooms.Dock = DockStyle.Fill;
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.ReadOnly = true;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.MultiSelect = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.CellClick += DgvRooms_CellClick;

            tab.Controls.Add(dgvRooms);
            tab.Controls.Add(searchPanel);
            tab.Controls.Add(inputPanel);
        }

        private void InitBedTab(TabPage tab)
        {
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 145;
            inputPanel.BackColor = Color.FromArgb(245, 247, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "床位管理";
            lblTitle.Font = new Font("Microsoft YaHei UI", 15, FontStyle.Bold);
            lblTitle.Left = 20;
            lblTitle.Top = 15;
            lblTitle.Width = 180;

            Label lblRoom = new Label();
            lblRoom.Text = "所属房间：";
            lblRoom.Left = 20;
            lblRoom.Top = 60;
            lblRoom.Width = 80;

            cmbBedRoom = new ComboBox();
            cmbBedRoom.Left = 100;
            cmbBedRoom.Top = 56;
            cmbBedRoom.Width = 180;
            cmbBedRoom.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblBedNo = new Label();
            lblBedNo.Text = "床位号：";
            lblBedNo.Left = 300;
            lblBedNo.Top = 60;
            lblBedNo.Width = 70;

            txtBedNo = new TextBox();
            txtBedNo.Left = 370;
            txtBedNo.Top = 56;
            txtBedNo.Width = 120;

            Label lblStatus = new Label();
            lblStatus.Text = "床位状态：";
            lblStatus.Left = 510;
            lblStatus.Top = 60;
            lblStatus.Width = 80;

            cmbBedStatus = new ComboBox();
            cmbBedStatus.Left = 590;
            cmbBedStatus.Top = 56;
            cmbBedStatus.Width = 120;
            cmbBedStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBedStatus.Items.Add("空闲");
            cmbBedStatus.Items.Add("已入住");
            cmbBedStatus.Items.Add("维修中");
            cmbBedStatus.Items.Add("禁用");
            cmbBedStatus.SelectedIndex = 0;

            Button btnAdd = new Button();
            btnAdd.Text = "新增";
            btnAdd.Left = 730;
            btnAdd.Top = 45;
            btnAdd.Width = 75;
            btnAdd.Height = 30;
            btnAdd.Click += BtnAddBed_Click;

            Button btnUpdate = new Button();
            btnUpdate.Text = "修改";
            btnUpdate.Left = 815;
            btnUpdate.Top = 45;
            btnUpdate.Width = 75;
            btnUpdate.Height = 30;
            btnUpdate.Click += BtnUpdateBed_Click;

            Button btnDelete = new Button();
            btnDelete.Text = "删除";
            btnDelete.Left = 730;
            btnDelete.Top = 85;
            btnDelete.Width = 75;
            btnDelete.Height = 30;
            btnDelete.Click += BtnDeleteBed_Click;

            Button btnClear = new Button();
            btnClear.Text = "清空";
            btnClear.Left = 815;
            btnClear.Top = 85;
            btnClear.Width = 75;
            btnClear.Height = 30;
            btnClear.Click += BtnClearBed_Click;

            inputPanel.Controls.Add(lblTitle);
            inputPanel.Controls.Add(lblRoom);
            inputPanel.Controls.Add(cmbBedRoom);
            inputPanel.Controls.Add(lblBedNo);
            inputPanel.Controls.Add(txtBedNo);
            inputPanel.Controls.Add(lblStatus);
            inputPanel.Controls.Add(cmbBedStatus);
            inputPanel.Controls.Add(btnAdd);
            inputPanel.Controls.Add(btnUpdate);
            inputPanel.Controls.Add(btnDelete);
            inputPanel.Controls.Add(btnClear);

            Panel searchPanel = new Panel();
            searchPanel.Dock = DockStyle.Top;
            searchPanel.Height = 45;
            searchPanel.BackColor = Color.WhiteSmoke;

            Label lblSearch = new Label();
            lblSearch.Text = "查询：";
            lblSearch.Left = 20;
            lblSearch.Top = 14;
            lblSearch.Width = 60;

            txtBedSearch = new TextBox();
            txtBedSearch.Left = 80;
            txtBedSearch.Top = 10;
            txtBedSearch.Width = 220;

            Button btnSearch = new Button();
            btnSearch.Text = "查询";
            btnSearch.Left = 320;
            btnSearch.Top = 8;
            btnSearch.Width = 75;
            btnSearch.Height = 28;
            btnSearch.Click += BtnSearchBed_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "刷新";
            btnRefresh.Left = 405;
            btnRefresh.Top = 8;
            btnRefresh.Width = 75;
            btnRefresh.Height = 28;
            btnRefresh.Click += BtnRefreshBed_Click;

            Button btnStats = new Button();
            btnStats.Text = "刷新统计";
            btnStats.Left = 500;
            btnStats.Top = 8;
            btnStats.Width = 90;
            btnStats.Height = 28;
            btnStats.Click += BtnRefreshStatistics_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtBedSearch);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnRefresh);
            searchPanel.Controls.Add(btnStats);

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.SplitterDistance = 300;

            dgvBeds = new DataGridView();
            dgvBeds.Dock = DockStyle.Fill;
            dgvBeds.AllowUserToAddRows = false;
            dgvBeds.ReadOnly = true;
            dgvBeds.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBeds.MultiSelect = false;
            dgvBeds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBeds.CellClick += DgvBeds_CellClick;

            dgvStatistics = new DataGridView();
            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            split.Panel1.Controls.Add(dgvBeds);
            split.Panel2.Controls.Add(dgvStatistics);

            tab.Controls.Add(split);
            tab.Controls.Add(searchPanel);
            tab.Controls.Add(inputPanel);
        }

        private void LoadAllData()
        {
            LoadBuildings();
            LoadBuildingCombo();
            LoadRooms();
            LoadRoomCombo();
            LoadBeds();
            LoadStatistics();
        }

        private void LoadBuildings()
        {
            dgvBuildings.DataSource = DormitoryService.SearchBuildings(txtBuildingSearch == null ? "" : txtBuildingSearch.Text.Trim());
            SetBuildingHeaders();
        }

        private void LoadBuildingCombo()
        {
            DataTable table = DormitoryService.GetBuildings();
            cmbRoomBuilding.DataSource = table;
            cmbRoomBuilding.DisplayMember = "building_name";
            cmbRoomBuilding.ValueMember = "id";
        }

        private void LoadRooms()
        {
            dgvRooms.DataSource = DormitoryService.SearchRooms(txtRoomSearch == null ? "" : txtRoomSearch.Text.Trim());
            SetRoomHeaders();
        }

        private void LoadRoomCombo()
        {
            DataTable table = DormitoryService.GetRoomComboData();
            cmbBedRoom.DataSource = table;
            cmbBedRoom.DisplayMember = "room_name";
            cmbBedRoom.ValueMember = "id";
        }

        private void LoadBeds()
        {
            dgvBeds.DataSource = DormitoryService.SearchBeds(txtBedSearch == null ? "" : txtBedSearch.Text.Trim());
            SetBedHeaders();
        }

        private void LoadStatistics()
        {
            dgvStatistics.DataSource = DormitoryService.GetDormitoryStatistics();
        }

        private void SetBuildingHeaders()
        {
            if (dgvBuildings.Columns.Count == 0)
            {
                return;
            }

            dgvBuildings.Columns["id"].Visible = false;
            dgvBuildings.Columns["building_no"].HeaderText = "楼栋编号";
            dgvBuildings.Columns["building_name"].HeaderText = "楼栋名称";
            dgvBuildings.Columns["floors"].HeaderText = "楼层数";
            dgvBuildings.Columns["area"].HeaderText = "区域";
            dgvBuildings.Columns["status"].HeaderText = "状态";
            dgvBuildings.Columns["created_at"].HeaderText = "创建时间";
        }

        private void SetRoomHeaders()
        {
            if (dgvRooms.Columns.Count == 0)
            {
                return;
            }

            dgvRooms.Columns["id"].Visible = false;
            dgvRooms.Columns["building_id"].Visible = false;
            dgvRooms.Columns["building_no"].HeaderText = "楼栋编号";
            dgvRooms.Columns["building_name"].HeaderText = "楼栋名称";
            dgvRooms.Columns["room_no"].HeaderText = "房间号";
            dgvRooms.Columns["floor_no"].HeaderText = "楼层";
            dgvRooms.Columns["capacity"].HeaderText = "容量";
            dgvRooms.Columns["room_status"].HeaderText = "房间状态";
            dgvRooms.Columns["total_beds"].HeaderText = "床位总数";
            dgvRooms.Columns["free_beds"].HeaderText = "空床位数";
            dgvRooms.Columns["created_at"].HeaderText = "创建时间";
        }

        private void SetBedHeaders()
        {
            if (dgvBeds.Columns.Count == 0)
            {
                return;
            }

            dgvBeds.Columns["id"].Visible = false;
            dgvBeds.Columns["room_id"].Visible = false;
            dgvBeds.Columns["student_id"].Visible = false;
            dgvBeds.Columns["room_full_name"].HeaderText = "所属房间";
            dgvBeds.Columns["building_no"].HeaderText = "楼栋编号";
            dgvBeds.Columns["room_no"].HeaderText = "房间号";
            dgvBeds.Columns["bed_no"].HeaderText = "床位号";
            dgvBeds.Columns["status"].HeaderText = "床位状态";
            dgvBeds.Columns["student_no"].HeaderText = "学号";
            dgvBeds.Columns["student_name"].HeaderText = "学生姓名";
            dgvBeds.Columns["created_at"].HeaderText = "创建时间";
        }

        private Building GetBuildingFromInput()
        {
            Building building = new Building();
            building.Id = selectedBuildingId;
            building.BuildingNo = txtBuildingNo.Text.Trim();
            building.BuildingName = txtBuildingName.Text.Trim();

            int floors = 0;
            int.TryParse(txtFloors.Text.Trim(), out floors);
            building.Floors = floors;

            building.Area = txtArea.Text.Trim();
            building.Status = cmbBuildingStatus.Text.Trim();

            return building;
        }

        private Room GetRoomFromInput()
        {
            Room room = new Room();
            room.Id = selectedRoomId;

            if (cmbRoomBuilding.SelectedValue != null)
            {
                room.BuildingId = Convert.ToInt32(cmbRoomBuilding.SelectedValue);
            }

            room.RoomNo = txtRoomNo.Text.Trim();

            int floorNo = 0;
            int.TryParse(txtFloorNo.Text.Trim(), out floorNo);
            room.FloorNo = floorNo;

            int capacity = 0;
            int.TryParse(txtCapacity.Text.Trim(), out capacity);
            room.Capacity = capacity;

            room.RoomStatus = cmbRoomStatus.Text.Trim();

            return room;
        }

        private Bed GetBedFromInput()
        {
            Bed bed = new Bed();
            bed.Id = selectedBedId;

            if (cmbBedRoom.SelectedValue != null)
            {
                bed.RoomId = Convert.ToInt32(cmbBedRoom.SelectedValue);
            }

            bed.BedNo = txtBedNo.Text.Trim();
            bed.Status = cmbBedStatus.Text.Trim();

            return bed;
        }

        private void BtnAddBuilding_Click(object sender, EventArgs e)
        {
            Building building = GetBuildingFromInput();

            bool success = DormitoryService.AddBuilding(building, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearBuildingInput();
                LoadBuildings();
                LoadBuildingCombo();
            }
        }

        private void BtnUpdateBuilding_Click(object sender, EventArgs e)
        {
            Building building = GetBuildingFromInput();

            bool success = DormitoryService.UpdateBuilding(building, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearBuildingInput();
                LoadBuildings();
                LoadBuildingCombo();
                LoadRooms();
                LoadRoomCombo();
                LoadBeds();
                LoadStatistics();
            }
        }

        private void BtnDeleteBuilding_Click(object sender, EventArgs e)
        {
            if (selectedBuildingId <= 0)
            {
                MessageBox.Show("请先选择要删除的楼栋");
                return;
            }

            DialogResult result = MessageBox.Show(
                "删除楼栋会同时删除该楼栋下的房间和床位，确定删除吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = DormitoryService.DeleteBuilding(
                selectedBuildingId,
                txtBuildingName.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearBuildingInput();
                LoadAllData();
            }
        }

        private void BtnClearBuilding_Click(object sender, EventArgs e)
        {
            ClearBuildingInput();
        }

        private void BtnSearchBuilding_Click(object sender, EventArgs e)
        {
            LoadBuildings();
        }

        private void BtnRefreshBuilding_Click(object sender, EventArgs e)
        {
            txtBuildingSearch.Text = "";
            LoadBuildings();
        }

        private void DgvBuildings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvBuildings.Rows[e.RowIndex];

            selectedBuildingId = Convert.ToInt32(row.Cells["id"].Value);
            txtBuildingNo.Text = row.Cells["building_no"].Value.ToString();
            txtBuildingName.Text = row.Cells["building_name"].Value.ToString();
            txtFloors.Text = row.Cells["floors"].Value.ToString();
            txtArea.Text = row.Cells["area"].Value.ToString();
            cmbBuildingStatus.Text = row.Cells["status"].Value.ToString();
        }

        private void ClearBuildingInput()
        {
            selectedBuildingId = 0;
            txtBuildingNo.Text = "";
            txtBuildingName.Text = "";
            txtFloors.Text = "";
            txtArea.Text = "";
            cmbBuildingStatus.SelectedIndex = 0;
            dgvBuildings.ClearSelection();
        }

        private void BtnAddRoom_Click(object sender, EventArgs e)
        {
            Room room = GetRoomFromInput();

            bool success = DormitoryService.AddRoom(room, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearRoomInput();
                LoadRooms();
                LoadRoomCombo();
                LoadBeds();
                LoadStatistics();
            }
        }

        private void BtnUpdateRoom_Click(object sender, EventArgs e)
        {
            Room room = GetRoomFromInput();

            bool success = DormitoryService.UpdateRoom(room, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearRoomInput();
                LoadRooms();
                LoadRoomCombo();
                LoadBeds();
                LoadStatistics();
            }
        }

        private void BtnDeleteRoom_Click(object sender, EventArgs e)
        {
            if (selectedRoomId <= 0)
            {
                MessageBox.Show("请先选择要删除的房间");
                return;
            }

            DialogResult result = MessageBox.Show(
                "删除房间会同时删除该房间下的床位，确定删除吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = DormitoryService.DeleteRoom(
                selectedRoomId,
                txtRoomNo.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearRoomInput();
                LoadRooms();
                LoadRoomCombo();
                LoadBeds();
                LoadStatistics();
            }
        }

        private void BtnClearRoom_Click(object sender, EventArgs e)
        {
            ClearRoomInput();
        }

        private void BtnSearchRoom_Click(object sender, EventArgs e)
        {
            LoadRooms();
        }

        private void BtnRefreshRoom_Click(object sender, EventArgs e)
        {
            txtRoomSearch.Text = "";
            LoadRooms();
        }

        private void DgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvRooms.Rows[e.RowIndex];

            selectedRoomId = Convert.ToInt32(row.Cells["id"].Value);
            cmbRoomBuilding.SelectedValue = Convert.ToInt32(row.Cells["building_id"].Value);
            txtRoomNo.Text = row.Cells["room_no"].Value.ToString();
            txtFloorNo.Text = row.Cells["floor_no"].Value.ToString();
            txtCapacity.Text = row.Cells["capacity"].Value.ToString();
            cmbRoomStatus.Text = row.Cells["room_status"].Value.ToString();
        }

        private void ClearRoomInput()
        {
            selectedRoomId = 0;
            txtRoomNo.Text = "";
            txtFloorNo.Text = "";
            txtCapacity.Text = "";
            cmbRoomStatus.SelectedIndex = 0;

            if (cmbRoomBuilding.Items.Count > 0)
            {
                cmbRoomBuilding.SelectedIndex = 0;
            }

            dgvRooms.ClearSelection();
        }

        private void BtnAddBed_Click(object sender, EventArgs e)
        {
            Bed bed = GetBedFromInput();

            bool success = DormitoryService.AddBed(bed, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearBedInput();
                LoadBeds();
                LoadRooms();
                LoadStatistics();
            }
        }

        private void BtnUpdateBed_Click(object sender, EventArgs e)
        {
            Bed bed = GetBedFromInput();

            bool success = DormitoryService.UpdateBed(bed, out string message);
            MessageBox.Show(message);

            if (success)
            {
                ClearBedInput();
                LoadBeds();
                LoadRooms();
                LoadStatistics();
            }
        }

        private void BtnDeleteBed_Click(object sender, EventArgs e)
        {
            if (selectedBedId <= 0)
            {
                MessageBox.Show("请先选择要删除的床位");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定要删除该床位吗？",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool success = DormitoryService.DeleteBed(
                selectedBedId,
                txtBedNo.Text.Trim(),
                out string message
            );

            MessageBox.Show(message);

            if (success)
            {
                ClearBedInput();
                LoadBeds();
                LoadRooms();
                LoadStatistics();
            }
        }

        private void BtnClearBed_Click(object sender, EventArgs e)
        {
            ClearBedInput();
        }

        private void BtnSearchBed_Click(object sender, EventArgs e)
        {
            LoadBeds();
        }

        private void BtnRefreshBed_Click(object sender, EventArgs e)
        {
            txtBedSearch.Text = "";
            LoadBeds();
        }

        private void BtnRefreshStatistics_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void DgvBeds_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvBeds.Rows[e.RowIndex];

            selectedBedId = Convert.ToInt32(row.Cells["id"].Value);
            cmbBedRoom.SelectedValue = Convert.ToInt32(row.Cells["room_id"].Value);
            txtBedNo.Text = row.Cells["bed_no"].Value.ToString();
            cmbBedStatus.Text = row.Cells["status"].Value.ToString();
        }

        private void ClearBedInput()
        {
            selectedBedId = 0;
            txtBedNo.Text = "";
            cmbBedStatus.SelectedIndex = 0;

            if (cmbBedRoom.Items.Count > 0)
            {
                cmbBedRoom.SelectedIndex = 0;
            }

            dgvBeds.ClearSelection();
        }
    }
}