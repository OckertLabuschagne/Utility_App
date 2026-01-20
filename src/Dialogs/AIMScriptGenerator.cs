using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

using Npgsql;

using Utilities.Models.AIM;

using Newtonsoft.Json;
using Utilities.Models;
using System.Configuration;
using NPOI.OpenXmlFormats.Dml;
using static NPOI.HSSF.Util.HSSFColor;

namespace Utilities.Dialogs
{
    public partial class AIMScriptGenerator : Form
    {
        Permission _currentPermission;
        Policy _currentPolicy;
        PolicyDetail _currentPolicyDetail;
        RolePolicyMap _currentRolePolicyMap;
        Role _currentRole;

        List<Role> _roles = new List<Role>();
        List<Policy> _policies = new List<Policy>();

        PermissionDefinition _permissionDefinition;

        string _fileName,
            _dataFileFolder;
        bool _loadData = false;
        ConnectionStringSettings _currentConnectionString;

        public AIMScriptGenerator()
        {
            InitializeComponent();
            colPermissions.DisplayMember = "Name";
            colPDPolicy.DisplayMember = "Name";
            colPRMPolicy.DisplayMember = "Name";
            colRole.DisplayMember = "Name";
            colPermissions.ValueMember = "Id";
            colPDPolicy.ValueMember = "Id";
            colPRMPolicy.ValueMember = "Id";
            colRole.ValueMember = "Id";
            //Get the roles
            _currentConnectionString = ConfigurationManager.ConnectionStrings["Dev1 IAM"];
            LoadRoles();
            LoadPolicies();
            _dataFileFolder = Path.Combine(Properties.Settings.Default.DataFolder, "IAM Projects");
            tstxtbTicketNumber.Text = Properties.Settings.Default.IAMTickerNumber;
        }

        private void dgvPermissions_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var value = dgvPermissions[e.ColumnIndex, e.RowIndex].Value;

            switch(e.ColumnIndex)
            {
                case 1:
                    _currentPermission.DisplayName = value as string;
                    break;
                case 2:
                    _currentPermission.Description = value as string;
                    break;
                case 7:
                    var parts = (value as string).Split('.');
                    _currentPermission.ExternalAccessAllowed = parts[0].ToLower() == "external";
                    _currentPermission.LineOfBusiness = parts[1];
                    _currentPermission.Feature = parts[2];
                    _currentPermission.Function = parts[3];
                    dgvPermissions[3, e.RowIndex].Value = _currentPermission.ExternalAccessAllowed;
                    dgvPermissions[4, e.RowIndex].Value = _currentPermission.LineOfBusiness;
                    dgvPermissions[5, e.RowIndex].Value = _currentPermission.Feature;
                    dgvPermissions[6, e.RowIndex].Value = _currentPermission.Function;
                    _currentPermission.Name = value as string;
                    break;
            }
        }

        private void dgvPermissions_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_loadData) 
                return;
            _currentPermission = new Permission()
            {
                Id = Guid.NewGuid()
            };
            _permissionDefinition.Permissions.Add(_currentPermission);
            dgvPermissions[0, e.RowIndex - 1].Value = _currentPermission.Id;
            colPermissions.Items.Clear();
            colPermissions.Items.AddRange(_permissionDefinition.Permissions.ToArray());
        }

        private void dgvPolicies_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var value = dgvPolicies[e.ColumnIndex, e.RowIndex].Value;
            switch (e.ColumnIndex)
            {
                case 1:
                    _currentPolicy.Name = value as string;
                    break;
                case 2:
                    _currentPolicy.ExternalAccessAllowed = (bool)value;
                    break;
            }
        }

        private void dgvPolicies_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_loadData)
                return;
            _currentPolicy = new Policy()
            {
                Id = Guid.NewGuid()
            };
            _permissionDefinition.Policies.Add(_currentPolicy);
            dgvPolicies[0, e.RowIndex - 1].Value = _currentPolicy.Id;
            colPDPolicy.Items.Clear();
            colPRMPolicy.Items.Clear();
            colPDPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
            colPRMPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
        }

        private void dgvPolicDetail_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var value = dgvPolicDetail[e.ColumnIndex, e.RowIndex].Value;
            switch (e.ColumnIndex)
            {
                case 1:
                    _currentPolicyDetail.PermissionId = (Guid?)value;
                    var permission = _permissionDefinition.Permissions.Where(p => p.Id == (Guid)value).FirstOrDefault();
                    if (permission != null)
                        _currentPolicyDetail.PermissionIdVariable = permission.VariableName;
                    break;
                case 2:
                    _currentPolicyDetail.PolicyId = (Guid?)value;
                    var policy = _policies.Where(p => p.Id == (Guid)value).FirstOrDefault() ?? _permissionDefinition.Policies.Where(p => p.Id == (Guid)value).FirstOrDefault();
                    if (!_permissionDefinition.PoliciesUsed.Any(p => p.Id == policy.Id))
                        _permissionDefinition.PoliciesUsed.Add(policy);
                    _currentPolicyDetail.PolicyIdVariable = policy.VariableName;
                    break;
                case 3:
                    _currentPolicyDetail.Delete = (bool)value;
                    break;  

            }
        }

        private void dgvRolePolicyMap_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var value = dgvRolePolicyMap[e.ColumnIndex, e.RowIndex].Value;
            switch (e.ColumnIndex)
            {
                case 1:
                    _currentRolePolicyMap.PolicyId = (Guid?)value;
                    var policy = _policies.Where(p => p.Id == (Guid)value).FirstOrDefault() ?? _permissionDefinition.Policies.Where(p => p.Id == (Guid)value).FirstOrDefault();
                    if (!_permissionDefinition.PoliciesUsed.Any(p => p.Id == policy.Id))
                        _permissionDefinition.PoliciesUsed.Add(policy);
                    _currentRolePolicyMap.PolicyIdVariable = policy.VariableName;
                    break;
                case 2:
                    var userRole = _roles.Where(r => r.Id == (Guid)value).FirstOrDefault() ?? _permissionDefinition.Roles.Where(r => r.Id == (Guid)value).FirstOrDefault();
                    if (!_permissionDefinition.RolesUsed.Any(u => u.Id == userRole.Id))
                        _permissionDefinition.RolesUsed.Add(userRole);
                    _currentRolePolicyMap.RoleId = (Guid?)value;
                    _currentRolePolicyMap.RoleIdVariable = userRole.VariableName;
                    break;
                case 3:
                    _currentRolePolicyMap.Delete = (bool)value;
                    break;
            }
        }

        private void dgvPolicDetail_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_loadData)
                return;
            _currentPolicyDetail = new PolicyDetail()
            {
                Id = Guid.NewGuid()
            };
            _permissionDefinition.PolicyDetails.Add(_currentPolicyDetail);
            dgvPolicDetail[0, e.RowIndex - 1].Value = _currentPolicyDetail.Id;
        }

        private void dgvRolePolicyMap_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_loadData)
                return;
            _currentRolePolicyMap = new RolePolicyMap()
            {
                Id = Guid.NewGuid()
            };
            _permissionDefinition.RolePolicyMaps.Add(_currentRolePolicyMap);
            dgvRolePolicyMap[0, e.RowIndex - 1].Value = _currentRolePolicyMap.Id;
            colRole.Items.Clear();
            colRole.Items.AddRange(_roles.ToArray());
            colRole.Items.AddRange(_permissionDefinition.Roles.ToArray());
        }

        private void dgvRoles_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var value = dgvRoles[e.ColumnIndex, e.RowIndex].Value;
            switch (e.ColumnIndex)
            {
                case 1:
                    _currentRole.Description = value as string;
                    break;
                case 2:
                    _currentRole.ExternalAccessAllowed = (bool)value;
                    break;
                case 3:
                    _currentRole.Name = value as string;
                    break;
                case 4:
                    _currentRole.IsVisible = (bool)value;
                    break;
            }
        }

        private void dgvRoles_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (_loadData)
                return;
            _currentRole = new Role
            {
                Id = Guid.NewGuid()
            };
            _permissionDefinition.Roles.Add(_currentRole);
            dgvRoles[0, e.RowIndex - 1].Value = _currentRole.Id;
        }

        private void dgvPermissions_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPermissions[0, e.RowIndex].Value != null)
                _currentPermission = _permissionDefinition.Permissions.FirstOrDefault(p => p.Id == (Guid)dgvPermissions[0, e.RowIndex].Value);
        }

        private void dgvPolicies_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPolicies[0, e.RowIndex].Value != null)
                _currentPolicy = _permissionDefinition.Policies.FirstOrDefault(p => p.Id == (Guid)dgvPolicies[0, e.RowIndex].Value);
        }

        private void dgvPolicDetail_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPolicDetail[0, e.RowIndex].Value != null)
                _currentPolicyDetail = _permissionDefinition.PolicyDetails.FirstOrDefault(p => p.Id == (Guid)dgvPolicDetail[0, e.RowIndex].Value);
        }

        private void dgvRolePolicyMap_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvRolePolicyMap[0, e.RowIndex].Value != null)
                _currentRolePolicyMap = _permissionDefinition.RolePolicyMaps.FirstOrDefault(p => p.Id == (Guid)dgvRolePolicyMap[0, e.RowIndex].Value);
        }

        private void dgvRoles_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvRoles[0, e.RowIndex].Value != null)
                _currentRole = _permissionDefinition.Roles.FirstOrDefault(p => p.Id == (Guid)dgvRoles[0,e.RowIndex].Value);
        }

        private void dgvPermissions_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_loadData)
                return;
            var firstRow = e.RowIndex;
            for(int i = 0; i < e.RowCount; i++)
            {
                var permission = _permissionDefinition.Permissions.FirstOrDefault(p => p.Id == (Guid)dgvPermissions[0, firstRow + i].Value);
                _permissionDefinition.Permissions.Remove(permission);
            }
            colPermissions.Items.Clear();
            colPermissions.Items.AddRange(_permissionDefinition.Permissions.ToArray());
        }

        private void dgvRoles_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_loadData)
                return;
            var firstRow = e.RowIndex;
            for (int i = 0; i < e.RowCount; i++)
            {
                var role = _permissionDefinition.Roles.FirstOrDefault(r => r.Id == (Guid)dgvRoles[0, firstRow + i].Value);
                _permissionDefinition.Roles.Remove(role);
            }
            colRole.Items.Clear();
            colRole.Items.AddRange(_roles.ToArray());
            colRole.Items.AddRange(_permissionDefinition.Roles.ToArray());
        }

        private void dgvPolicies_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_loadData)
                return;
            var firstRow = e.RowIndex;
            for (int i = 0; i < e.RowCount; i++)
            {
                var police = _permissionDefinition.Policies.FirstOrDefault(p => p.Id == (Guid)dgvPolicies[0, firstRow + i].Value);
                _permissionDefinition.Policies.Remove(police);
            }
            colPDPolicy.Items.Clear();
            colPRMPolicy.Items.Clear();
            colPDPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
            colPRMPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
        }

        private void dgvPolicDetail_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_loadData)
                return;
            var firstRow = e.RowIndex;
            for (int i = 0; i < e.RowCount; i++)
            {
                if (dgvPolicDetail[0, firstRow - 1].Value != null)
                {
                    var policyDetail = _permissionDefinition.PolicyDetails.FirstOrDefault(p => p.Id == (Guid)dgvPolicDetail[0, firstRow - 1].Value);
                    _permissionDefinition.PolicyDetails.Remove(policyDetail);
                }
            }
        }

        private void dgvRolePolicyMap_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_loadData)
                return;
            var firstRow = e.RowIndex;
            for (int i = 0; i < e.RowCount; i++)
            {
                if (dgvRolePolicyMap[0, firstRow].Value != null)
                {
                    var rolePolicy = _permissionDefinition.RolePolicyMaps.FirstOrDefault(r => r.Id == (Guid)dgvRolePolicyMap[0, firstRow].Value);
                    _permissionDefinition.RolePolicyMaps.Remove(rolePolicy);
                }
            }
        }

        private void tsbtnNew_Click(object sender, EventArgs e)
        {
            _permissionDefinition = new PermissionDefinition();
            EnableUI();
        }

        private void EnableUI()
        {
            dgvPermissions.Enabled = true;
            dgvPolicDetail.Enabled = true;
            dgvPolicies.Enabled = true;
            dgvRolePolicyMap.Enabled = true;
        }

        private void tsbtnOpenDefinitions_Click(object sender, EventArgs e)
        {
            _loadData = true;
            OpenFileDialog dialog = new OpenFileDialog()
            {
                InitialDirectory = _dataFileFolder,
                Filter = "JSON files(*.json)|*.json|All files(*.*)|*.*",
                Title = "Open Permission Definitions",
            };
            if(dialog.ShowDialog() == DialogResult.OK)
            {
                _fileName = dialog.FileName;
                if (File.Exists(_fileName))
                {
                    using (var reader = new StreamReader(_fileName))
                    {
                        _permissionDefinition = JsonConvert.DeserializeObject<PermissionDefinition>(reader.ReadToEnd());
                        reader.Close();
                    }
                    dgvPermissions.Rows.Clear();
                    dgvPolicies.Rows.Clear();
                    dgvPolicDetail.Rows.Clear();
                    dgvRolePolicyMap.Rows.Clear();
                    foreach(var permission in _permissionDefinition.Permissions)
                    {
                        dgvPermissions.Rows.Add(permission.Values);
                    }
                    foreach (var policy in _permissionDefinition.Policies)
                    {
                        dgvPolicies.Rows.Add(policy.Values);
                    }
                    foreach (var policyDetail in _permissionDefinition.PolicyDetails)
                    {
                        dgvPolicDetail.Rows.Add(policyDetail.Id
                            , _permissionDefinition.Permissions.FirstOrDefault(p => p.Id == policyDetail.PermissionId)
                            , _permissionDefinition.Policies.FirstOrDefault(p => p.Id == policyDetail.PolicyId)
                            , policyDetail.Delete);
                    }
                    foreach (var rolePolicyMap in _permissionDefinition.RolePolicyMaps)
                    {
                        dgvRolePolicyMap.Rows.Add(rolePolicyMap.Id
                            , _permissionDefinition.Policies.FirstOrDefault(p => p.Id == rolePolicyMap.PolicyId)
                            , _roles.FirstOrDefault(r => r.Id == rolePolicyMap.RoleId)
                            , rolePolicyMap.Delete);
                    }
                    foreach(var role in _permissionDefinition.Roles)
                    {
                        dgvRoles.Rows.Add(role.Values);
                    }
                    tsslblFileName.Text = _fileName;
                }
            }
            colRole.Items.Clear();
            colRole.Items.AddRange(_roles.ToArray());
            colRole.Items.AddRange(_permissionDefinition.Roles.ToArray());
            colPDPolicy.Items.Clear();
            colPRMPolicy.Items.Clear();
            colPDPolicy.Items.AddRange(_policies.ToArray());
            colPDPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
            colPRMPolicy.Items.AddRange(_policies.ToArray());
            colPRMPolicy.Items.AddRange(_permissionDefinition.Policies.ToArray());
            colPermissions.Items.Clear();
            colPermissions.Items.AddRange(_permissionDefinition.Permissions.ToArray());
            tstxtbTicketNumber.Text = _permissionDefinition.TicketNumber;
            _loadData = false;
            EnableUI();
        }

        private void tsbtnSaveDefinitions_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(_fileName))
            {
                SaveFileDialog dialog = new SaveFileDialog()
                {
                    InitialDirectory = _dataFileFolder,
                    Filter = "JSON files(*.json)|*.json|All files(*.*)|*.*",
                    Title = "Save Permission Definitions",
                };
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    _fileName = dialog.FileName;
                }
                else
                {
                    return;
                }
            }
            using (var writer = new StreamWriter(_fileName))
            {
                writer.Write(JsonConvert.SerializeObject(_permissionDefinition));
                writer.Flush();
            }
        }

        private void tsbtnCreateScript_Click(object sender, EventArgs e)
        {
            var script = new StringBuilder();
            script.AppendLine("DO");
            script.AppendLine("$do$");
            script.AppendLine();

            script.AppendLine("--Declare variables");

            foreach (var role in _permissionDefinition.RolesUsed)
            {
                script.AppendLine($"declare {role.VariableName} uuid;");
            }
            foreach(var policy in _permissionDefinition.PoliciesUsed)
            {
                script.AppendLine($"declare {policy.VariableName} uuid;");
            }
            foreach (var permission in _permissionDefinition.Permissions)
            {
                script.AppendLine($"declare {permission.VariableName} uuid;");
            }

            script.AppendLine();
            script.AppendLine("BEGIN");
            script.AppendLine("--Role");
            foreach (var role in _permissionDefinition.Roles)
            {
                script.AppendLine(role.ToInsertStatement());
                script.AppendLine();
            }
            script.AppendLine();

            script.AppendLine("--Permission");
            foreach (var permission in _permissionDefinition.Permissions)
            {
                script.AppendLine(permission.ToInsertStatement());
                script.AppendLine();
            }
            script.AppendLine();

            script.AppendLine("--Policy");
            foreach (var policy in _permissionDefinition.PoliciesUsed)
            {
                script.AppendLine(policy.ToInsertStatement());
                script.AppendLine();
            }
            script.AppendLine();

            script.AppendLine("--Get Role Ids");
            foreach (var role in _permissionDefinition.RolesUsed)
            {
                script.AppendLine(role.ToGetId());
            }
            script.AppendLine();

            script.AppendLine("--Get Permission Ids");
            foreach (var permission in _permissionDefinition.Permissions)
            {
                script.AppendLine(permission.ToGetId());
            }
            script.AppendLine();

            script.AppendLine("--Get Policy Ids");
            foreach (var policy in _permissionDefinition.Policies)
            {
                script.AppendLine(policy.ToGetId());
            }
            script.AppendLine();

            script.AppendLine("--Policy Detail");
            foreach (var policyDetail in _permissionDefinition.PolicyDetails)
            {
                script.AppendLine(policyDetail.ToInsertStatement());
                script.AppendLine();
            }
            script.AppendLine();

            script.AppendLine("--Role Policy Map");
            foreach (var rolePolicyMap in _permissionDefinition.RolePolicyMaps)
            {
                script.AppendLine(rolePolicyMap.ToInsertStatement());
                script.AppendLine();
            }
            script.AppendLine();

            script.AppendLine("--Effective permissions");
            foreach (var permission in _permissionDefinition.Permissions)
            {
                script.AppendLine("INSERT INTO iamhub.user_effective_permission (user_id, location_id, permission_id, permission_name, customer_id)");
                script.AppendLine("SELECT DISTINCT ra.user_id user_id, ra.location_id location_id, p.id permission_id, p.name permission_name, ra.customer_id customer_id");
                script.AppendLine("FROM iamhub.role_assignment ra");
                script.AppendLine("JOIN iamhub.role_policy_map rpm ON ra.role_id = rpm.role_id");
                script.AppendLine("JOIN iamhub.policy_detail pd ON pd.policy_id = rpm.policy_id");
                script.AppendLine("JOIN iamhub.permission p ON p.id = pd.permission_id");
                script.AppendLine("left outer join iamhub.user_effective_permission p2");
                script.AppendLine("on ra.user_id = p2.user_id");
                script.AppendLine("and ra.location_id = p2.location_id");
                script.AppendLine("and p.id = p2.permission_id");
                script.AppendLine($"where p.name = '{permission.Name}'");
                script.AppendLine("and ra.location_id is not null");
                script.AppendLine("and p2.user_id is null;");
                script.AppendLine();
            }
            script.AppendLine("END");
            script.AppendLine("$do$");
            fctxtbScript.Text = script.ToString();
        }

        private void tsbtnSaveScript_Click(object sender, EventArgs e)
        {
            var userfolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var version = Properties.Settings.Default.IAMFolder;
            version = version.Substring(0,version.LastIndexOf("\\"));
            version = version.Substring(version.LastIndexOf("\\") + 1);
            SaveFileDialog dialog = new SaveFileDialog()
            {
                Filter = "SQL files(*.sql)|*.sql|All files(*.*)|*.*",
                Title = "Save Permission Script",
                InitialDirectory = Path.Combine(userfolder, Properties.Settings.Default.IAMFolder),
                FileName = Path.Combine($"V{version}.{DateTime.Now:yyyyMMddHHmm}__{_permissionDefinition.TicketNumber.Replace('-', '_').Replace(' ', '_')}.sql")
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                fctxtbScript.SaveToFile(dialog.FileName, Encoding.ASCII);
            }
        }

        private void LoadPolicies()
        {
            try
            {
                using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(_currentConnectionString.ConnectionString))
                {
                    npgsqlConnection.Open();
                    var command = npgsqlConnection.CreateCommand();
                    command.CommandText = "SELECT * FROM iamhub.policy WHERE customer_id IS NULL";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _policies.Add(
                                new Policy
                                {
                                    Id = (Guid)reader.GetValue(0),
                                    ExternalAccessAllowed = (bool)reader.GetValue(3),
                                    Name = reader.GetValue(4) as string,
                                }
                                );
                        }
                    }
                }

                colPDPolicy.Items.AddRange(_policies.ToArray());
                colPRMPolicy.Items.AddRange(_policies.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadRoles()
        {
            try
            {
                using (NpgsqlConnection npgsqlConnection = new NpgsqlConnection(_currentConnectionString.ConnectionString))
                {
                    npgsqlConnection.Open();
                    var command = npgsqlConnection.CreateCommand();
                    command.CommandText = "SELECT * FROM iamhub.role WHERE customer_id IS NULL";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _roles.Add(
                                new Role
                                {
                                    Id = (Guid)reader.GetValue(0),
                                    Description = reader.GetValue(3) as string,
                                    ExternalAccessAllowed = (bool)reader.GetValue(4),
                                    Name = reader.GetValue(5) as string,
                                    CustomerId = reader.GetValue(6) != DBNull.Value ? (Guid)reader.GetValue(6) : (Guid?)null,
                                    IsVisible = (bool)reader.GetValue(7)
                                }
                                );
                        }
                    }
                }

                colRole.Items.AddRange(_roles.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tstxtbTicketNumber_TextChanged(object sender, EventArgs e)
        {
            if(_permissionDefinition == null)
                _permissionDefinition = new PermissionDefinition();
            Properties.Settings.Default.IAMTickerNumber= tstxtbTicketNumber.Text;
            Properties.Settings.Default.Save();
            _permissionDefinition.TicketNumber = tstxtbTicketNumber.Text;
        }
    }
}
