<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee.aspx.cs" Inherits="WebApp.Employee" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Employee CRUD</title>

    <!-- Bootstrap 5 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

    <style>
        .text-danger { font-size: 0.85rem; }
        .is-invalid { border-color: #dc3545; }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="container mt-4">
        <h3 class="mb-3">Employee Management</h3>

        <asp:Button ID="btnAdd" runat="server"
            Text="Add Employee"
            CssClass="btn btn-primary mb-3"
            OnClick="btnAdd_Click" />

        <asp:Repeater ID="rptEmployees" runat="server" OnItemCommand="rptEmployees_ItemCommand">
            <HeaderTemplate>
                <table class="table table-bordered table-striped">
                    <thead class="table-dark">
                        <tr>
                            <th>ID</th>
                            <th>Name</th>
                            <th>Email</th>
                            <th>Department</th>
                            <th>Salary</th>
                            <th width="150">Action</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("EmployeeId") %></td>
                    <td><%# Eval("FirstName") %> <%# Eval("LastName") %></td>
                    <td><%# Eval("Email") %></td>
                    <td><%# Eval("Department") %></td>
                    <td><%# Eval("Salary") %></td>
                    <td>
                        <asp:LinkButton runat="server"
                            CommandName="EditRow"
                            CommandArgument='<%# Eval("EmployeeId") %>'
                            CssClass="btn btn-sm btn-warning me-1">Edit</asp:LinkButton>

                        <asp:LinkButton runat="server"
                            CommandName="DeleteRow"
                            CommandArgument='<%# Eval("EmployeeId") %>'
                            CssClass="btn btn-sm btn-danger"
                            OnClientClick="return confirm('Are you sure?');">Delete</asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <FooterTemplate></tbody></table></FooterTemplate>
        </asp:Repeater>
    </div>

    <!-- MODAL -->
    <div class="modal fade" id="employeeModal">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">

                <div class="modal-header">
                    <h5 class="modal-title">Employee</h5>
                    <button class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <asp:HiddenField ID="hfEmployeeId" runat="server" />

                    <div class="row mb-2">
                        <div class="col">
                            <asp:TextBox ID="txtFirstName" runat="server"
                                CssClass="form-control req" placeholder="First Name" />
                            <span class="text-danger d-none">First name required</span>
                        </div>
                        <div class="col">
                            <asp:TextBox ID="txtLastName" runat="server"
                                CssClass="form-control req" placeholder="Last Name" />
                            <span class="text-danger d-none">Last name required</span>
                        </div>
                    </div>

                    <div class="row mb-2">
                        <div class="col">
                            <asp:TextBox ID="txtEmail" runat="server"
                                CssClass="form-control email" placeholder="Email" />
                            <span class="text-danger d-none">Valid email required</span>
                        </div>
                        <div class="col">
                            <asp:TextBox ID="txtPhone" runat="server"
                                CssClass="form-control phone" placeholder="Phone" />
                            <span class="text-danger d-none">10 digit phone required</span>
                        </div>
                    </div>

                    <div class="row mb-2">
                        <div class="col">
                            <asp:DropDownList ID="ddlDepartment" runat="server"
                                CssClass="form-select req">
                                <asp:ListItem Value="">-- Select Department --</asp:ListItem>
                                <asp:ListItem>IT</asp:ListItem>
                                <asp:ListItem>HR</asp:ListItem>
                                <asp:ListItem>Finance</asp:ListItem>
                                <asp:ListItem>Sales</asp:ListItem>
                                <asp:ListItem>Admin</asp:ListItem>
                            </asp:DropDownList>
                            <span class="text-danger d-none">Department required</span>
                        </div>
                        <div class="col">
                            <asp:TextBox ID="txtSalary" runat="server"
                                CssClass="form-control salary" placeholder="Salary" />
                            <span class="text-danger d-none">Valid salary required</span>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <asp:Button ID="btnSave" runat="server"
                        Text="Save"
                        CssClass="btn btn-success"
                        Enabled="false"
                        OnClick="btnSave_Click" />
                    <button class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>

            </div>
        </div>
    </div>

    <!-- TOAST -->
    <div class="toast-container position-fixed top-0 end-0 p-3">
        <div id="actionToast" class="toast border-0">
            <div class="d-flex">
                <div class="toast-body" id="toastMessage"></div>
                <button class="btn-close btn-close-white me-2 m-auto"
                        data-bs-dismiss="toast"></button>
            </div>
        </div>
    </div>

    <!-- JS VALIDATION -->
  <script>
      function openModal() {
          new bootstrap.Modal(document.getElementById('employeeModal')).show();
      }

      function showToast(msg, type) {
          let t = document.getElementById('actionToast');
          t.className = 'toast text-bg-' + type + ' border-0';
          document.getElementById('toastMessage').innerText = msg;
          new bootstrap.Toast(t).show();
      }

      // ---------- FIELD VALIDATION  ----------
      function validateField(input) {
          let v = input.value.trim();
          let e = input.nextElementSibling;
          let ok = true;

          if (input.classList.contains('req') && v === '') ok = false;
          if (input.classList.contains('email') && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(v)) ok = false;
          if (input.classList.contains('phone') && !/^\d{10}$/.test(v)) ok = false;
          if (input.classList.contains('salary') && !/^\d+(\.\d{1,2})?$/.test(v)) ok = false;

          input.classList.toggle('is-invalid', !ok);
          e.classList.toggle('d-none', ok);

          return ok;
      }

      // ---------- FORM VALIDATION  ----------
      function isFormValidSilent() {
          let ok = true;

          document.querySelectorAll('#employeeModal .form-control, #employeeModal .form-select')
              .forEach(i => {
                  let v = i.value.trim();

                  if (i.classList.contains('req') && v === '') ok = false;
                  if (i.classList.contains('email') && !/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(v)) ok = false;
                  if (i.classList.contains('phone') && !/^\d{10}$/.test(v)) ok = false;
                  if (i.classList.contains('salary') && !/^\d+(\.\d{1,2})?$/.test(v)) ok = false;
              });

          return ok;
      }

      function toggleSave() {
          document.getElementById('<%= btnSave.ClientID %>').disabled = !isFormValidSilent();
      }

      function attachValidation() {
          document.querySelectorAll('#employeeModal input, #employeeModal select')
              .forEach(i => {
                  i.addEventListener('blur', function () {
                      validateField(this);   
                      toggleSave();          
                  });
                  i.addEventListener('change', function () {
                      validateField(this);
                      toggleSave();
                  });
              });
      }

      document.addEventListener('shown.bs.modal', function (e) {
          if (e.target.id === 'employeeModal') {
              attachValidation();
              toggleSave();
          }
      });
  </script>


</form>
</body>
</html>
