using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaReinscripciones
{
    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcAlumnos (con formularios dinámicos para Nuevo/Editar)
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcAlumnos : UcBase
    {
        private DataGridView dgv;
        private TextBox txtBuscar;
        private Button btnBuscar, btnNuevo, btnEditar, btnEliminar;

        public override void Inicializar()
        {
            this.Tag = "Gestión de alumnos";
            lblTitulo.Text = "👨‍🎓  Alumnos";

            btnNuevo = CrearBoton("+ Nuevo");
            btnEditar = CrearBoton("Editar");
            btnEliminar = CrearBoton("Eliminar", peligro: true);
            txtBuscar = CrearBuscador("Buscar nombre o matrícula...");
            btnBuscar = CrearBoton("🔍");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 9, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, btnNuevo, btnEditar, btnEliminar });
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            btnBuscar.Click += (s, e) => Cargar(txtBuscar.Text);
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Cargar(txtBuscar.Text); };
            btnNuevo.Click += (s, e) => MostrarFormularioAlumno();
            btnEditar.Click += (s, e) => EditarAlumno();
            btnEliminar.Click += (s, e) => EliminarAlumno();

            Cargar();
        }

        private void Cargar(string filtro = "")
        {
            string sql = @"SELECT Num_control AS Matrícula,
                              Nombre, Apellido_Paterno AS [Ap. Paterno],
                              Apellido_Materno AS [Ap. Materno],
                              Semestre, Carrera, Clave_Paquete AS Paquete
                       FROM alumnos";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE Nombre LIKE @f OR Num_control LIKE @f";
            sql += " ORDER BY Apellido_Paterno";

            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                if (!string.IsNullOrWhiteSpace(filtro))
                    da.SelectCommand.Parameters.AddWithValue("@f", "%" + filtro + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void MostrarFormularioAlumno(string numControlEditar = null)
        {
            // Crear formulario dinámico
            Form frm = new Form();
            frm.Text = numControlEditar == null ? "Nuevo Alumno" : "Editar Alumno";
            frm.Size = new System.Drawing.Size(450, 420);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;

            int y = 20;
            int labelX = 20;
            int fieldX = 130;
            int fieldW = 260;

            // Controles
            Label lblNum = new Label() { Text = "Número de control:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtNum = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            if (numControlEditar != null) txtNum.ReadOnly = true;
            frm.Controls.Add(lblNum);
            frm.Controls.Add(txtNum);

            y += 30;
            Label lblNom = new Label() { Text = "Nombre:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtNom = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblNom);
            frm.Controls.Add(txtNom);

            y += 30;
            Label lblApPat = new Label() { Text = "Apellido Paterno:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtApPat = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblApPat);
            frm.Controls.Add(txtApPat);

            y += 30;
            Label lblApMat = new Label() { Text = "Apellido Materno:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtApMat = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblApMat);
            frm.Controls.Add(txtApMat);

            y += 30;
            Label lblCarrera = new Label() { Text = "Carrera:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtCarrera = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblCarrera);
            frm.Controls.Add(txtCarrera);

            y += 30;
            Label lblSem = new Label() { Text = "Semestre:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtSem = new TextBox() { Location = new Point(fieldX, y - 3), Width = 60 };
            frm.Controls.Add(lblSem);
            frm.Controls.Add(txtSem);

            y += 30;
            Label lblCurp = new Label() { Text = "CURP:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtCurp = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblCurp);
            frm.Controls.Add(txtCurp);

            y += 30;
            Label lblPaq = new Label() { Text = "Paquete (opcional):", Location = new Point(labelX, y), AutoSize = true };
            ComboBox cboPaq = new ComboBox() { Location = new Point(fieldX, y - 3), Width = fieldW, DropDownStyle = ComboBoxStyle.DropDownList };
            // Cargar paquetes existentes
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter("SELECT Clave_Paquete FROM paquetes ORDER BY Clave_Paquete", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboPaq.DataSource = dt;
                cboPaq.DisplayMember = "Clave_Paquete";
                cboPaq.ValueMember = "Clave_Paquete";
                cboPaq.SelectedIndex = -1;
            }
            frm.Controls.Add(lblPaq);
            frm.Controls.Add(cboPaq);

            // Si es edición, cargar datos actuales
            if (numControlEditar != null)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    var cmd = new SqlCommand("SELECT Num_control, Nombre, Apellido_Paterno, Apellido_Materno, Carrera, Semestre, Curp, Clave_Paquete FROM alumnos WHERE Num_control=@num", cn);
                    cmd.Parameters.AddWithValue("@num", numControlEditar);
                    cn.Open();
                    var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtNum.Text = dr["Num_control"].ToString();
                        txtNom.Text = dr["Nombre"].ToString();
                        txtApPat.Text = dr["Apellido_Paterno"].ToString();
                        txtApMat.Text = dr["Apellido_Materno"].ToString();
                        txtCarrera.Text = dr["Carrera"].ToString();
                        txtSem.Text = dr["Semestre"].ToString();
                        txtCurp.Text = dr["Curp"].ToString();
                        if (dr["Clave_Paquete"] != DBNull.Value)
                            cboPaq.SelectedValue = dr["Clave_Paquete"].ToString();
                    }
                    dr.Close();
                }
            }

            // Botones
            Button btnGuardar = new Button() { Text = "Guardar", Location = new Point(100, y + 40), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelar = new Button() { Text = "Cancelar", Location = new Point(200, y + 40), Size = new Size(80, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.Click += (se, ev) => frm.Close();

            btnGuardar.Click += (se, ev) =>
            {
                // Validaciones
                if (string.IsNullOrWhiteSpace(txtNum.Text) || string.IsNullOrWhiteSpace(txtNom.Text))
                {
                    MessageBox.Show("Número de control y nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtSem.Text, out int sem))
                {
                    MessageBox.Show("Semestre debe ser un número entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    SqlCommand cmd;
                    if (numControlEditar == null)
                    {
                        cmd = new SqlCommand(@"INSERT INTO alumnos (Num_control, Nombre, Apellido_Paterno, Apellido_Materno, Carrera, Semestre, Curp, Clave_Paquete)
                                           VALUES (@num, @nom, @apPat, @apMat, @car, @sem, @curp, @paq)", cn);
                        cmd.Parameters.AddWithValue("@num", txtNum.Text);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"UPDATE alumnos SET Nombre=@nom, Apellido_Paterno=@apPat, Apellido_Materno=@apMat,
                                           Carrera=@car, Semestre=@sem, Curp=@curp, Clave_Paquete=@paq
                                           WHERE Num_control=@num", cn);
                        cmd.Parameters.AddWithValue("@num", numControlEditar);
                    }
                    cmd.Parameters.AddWithValue("@nom", txtNom.Text);
                    cmd.Parameters.AddWithValue("@apPat", txtApPat.Text);
                    cmd.Parameters.AddWithValue("@apMat", txtApMat.Text);
                    cmd.Parameters.AddWithValue("@car", txtCarrera.Text);
                    cmd.Parameters.AddWithValue("@sem", sem);
                    cmd.Parameters.AddWithValue("@curp", txtCurp.Text);
                    cmd.Parameters.AddWithValue("@paq", cboPaq.SelectedValue == null ? DBNull.Value : cboPaq.SelectedValue);
                    cmd.ExecuteNonQuery();
                }
                frm.DialogResult = DialogResult.OK;
                frm.Close();
                Cargar(txtBuscar.Text);
                MessageBox.Show("Operación completada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            frm.Controls.Add(btnGuardar);
            frm.Controls.Add(btnCancelar);
            frm.ShowDialog();
        }

        private void EditarAlumno()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un alumno para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string num = dgv.CurrentRow.Cells["Matrícula"].Value.ToString();
            MostrarFormularioAlumno(num);
        }

        private void EliminarAlumno()
        {
            if (dgv.CurrentRow == null) return;
            string num = dgv.CurrentRow.Cells["Matrícula"].Value.ToString();
            if (MessageBox.Show($"¿Eliminar alumno {num}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    // Borrar calificaciones
                    SqlCommand cmd = new SqlCommand("DELETE FROM registro_calificaciones WHERE Num_control = @num", cn);
                    cmd.Parameters.AddWithValue("@num", num);
                    cmd.ExecuteNonQuery();
                    // Borrar relación materia_paquete de los paquetes del alumno
                    cmd = new SqlCommand("DELETE FROM materia_paquete WHERE Clave_Paquete IN (SELECT Clave_Paquete FROM paquetes WHERE Clave_Paquete LIKE @prefijo)", cn);
                    cmd.Parameters.AddWithValue("@prefijo", num + "%");
                    cmd.ExecuteNonQuery();
                    // Borrar paquetes del alumno
                    cmd = new SqlCommand("DELETE FROM paquetes WHERE Clave_Paquete LIKE @prefijo", cn);
                    cmd.Parameters.AddWithValue("@prefijo", num + "%");
                    cmd.ExecuteNonQuery();
                    // Borrar alumno
                    cmd = new SqlCommand("DELETE FROM alumnos WHERE Num_control = @num", cn);
                    cmd.Parameters.AddWithValue("@num", num);
                    cmd.ExecuteNonQuery();
                }
                Cargar(txtBuscar.Text);
                MessageBox.Show("Alumno eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcMaterias (con formularios dinámicos)
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMaterias : UcBase
    {
        private DataGridView dgv;
        private TextBox txtBuscar;
        private Button btnBuscar, btnNuevo, btnEditar, btnEliminar;

        public override void Inicializar()
        {
            this.Tag = "Gestión de materias";
            lblTitulo.Text = "📚  Materias";

            btnNuevo = CrearBoton("+ Nueva");
            btnEditar = CrearBoton("Editar");
            btnEliminar = CrearBoton("Eliminar", peligro: true);
            txtBuscar = CrearBuscador("Buscar materia o clave...");
            btnBuscar = CrearBoton("🔍");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 9, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, btnNuevo, btnEditar, btnEliminar });
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            btnBuscar.Click += (s, e) => Cargar(txtBuscar.Text);
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Cargar(txtBuscar.Text); };
            btnNuevo.Click += (s, e) => MostrarFormularioMateria();
            btnEditar.Click += (s, e) => EditarMateria();
            btnEliminar.Click += (s, e) => EliminarMateria();

            Cargar();
        }

        private void Cargar(string filtro = "")
        {
            string sql = @"SELECT Clave_Materia AS Clave, Nombre, Creditos AS Créditos,
                              Prioridad, Prerequisito
                       FROM materias";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE Nombre LIKE @f OR Clave_Materia LIKE @f";
            sql += " ORDER BY Prioridad, Nombre";

            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                if (!string.IsNullOrWhiteSpace(filtro))
                    da.SelectCommand.Parameters.AddWithValue("@f", "%" + filtro + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void MostrarFormularioMateria(string claveEditar = null)
        {
            Form frm = new Form();
            frm.Text = claveEditar == null ? "Nueva Materia" : "Editar Materia";
            frm.Size = new System.Drawing.Size(450, 350);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;

            int y = 20;
            int labelX = 20;
            int fieldX = 130;
            int fieldW = 260;

            // Clave
            Label lblClave = new Label() { Text = "Clave (5 caracteres):", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtClave = new TextBox() { Location = new Point(fieldX, y - 3), Width = 100 };
            if (claveEditar != null) txtClave.ReadOnly = true;
            frm.Controls.Add(lblClave);
            frm.Controls.Add(txtClave);

            y += 30;
            Label lblNombre = new Label() { Text = "Nombre:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtNombre = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblNombre);
            frm.Controls.Add(txtNombre);

            y += 30;
            Label lblCreditos = new Label() { Text = "Créditos:", Location = new Point(labelX, y), AutoSize = true };
            NumericUpDown nudCreditos = new NumericUpDown() { Location = new Point(fieldX, y - 3), Width = 60, Minimum = 1, Maximum = 10, Value = 5 };
            frm.Controls.Add(lblCreditos);
            frm.Controls.Add(nudCreditos);

            y += 30;
            Label lblPrioridad = new Label() { Text = "Prioridad (1-3):", Location = new Point(labelX, y), AutoSize = true };
            NumericUpDown nudPrioridad = new NumericUpDown() { Location = new Point(fieldX, y - 3), Width = 60, Minimum = 1, Maximum = 3, Value = 1 };
            frm.Controls.Add(lblPrioridad);
            frm.Controls.Add(nudPrioridad);

            y += 30;
            Label lblPrereq = new Label() { Text = "Prerequisito:", Location = new Point(labelX, y), AutoSize = true };
            ComboBox cboPrereq = new ComboBox() { Location = new Point(fieldX, y - 3), Width = fieldW, DropDownStyle = ComboBoxStyle.DropDownList };
            frm.Controls.Add(lblPrereq);
            frm.Controls.Add(cboPrereq);

            // ========== CARGA SEGURA DEL COMBOBOX ==========
            DataTable dtMaterias = new DataTable();
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter("SELECT Clave_Materia, Nombre FROM materias ORDER BY Nombre", cn);
                da.Fill(dtMaterias);
            }

            // Crear la opción "Ninguno"
            DataRow rowNinguno = dtMaterias.NewRow();
            rowNinguno["Clave_Materia"] = DBNull.Value;
            rowNinguno["Nombre"] = "(Ninguno)";
            dtMaterias.Rows.InsertAt(rowNinguno, 0);

            cboPrereq.DataSource = dtMaterias;
            cboPrereq.DisplayMember = "Nombre";
            cboPrereq.ValueMember = "Clave_Materia";

            // Asegurar que haya al menos un elemento y seleccionar "Ninguno" por defecto
            if (cboPrereq.Items.Count > 0)
            {
                cboPrereq.SelectedIndex = 0;
            }
            else
            {
                // Fallback: agregar manualmente si por algún motivo el DataSource no generó items
                cboPrereq.Items.Add(new { Clave_Materia = DBNull.Value, Nombre = "(Ninguno)" });
                cboPrereq.DisplayMember = "Nombre";
                cboPrereq.ValueMember = "Clave_Materia";
                cboPrereq.SelectedIndex = 0;
            }

            // ========== CARGA DE DATOS EN EDICIÓN ==========
            if (claveEditar != null)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    var cmd = new SqlCommand("SELECT Nombre, Creditos, Prioridad, Prerequisito FROM materias WHERE Clave_Materia = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", claveEditar);
                    cn.Open();
                    var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtClave.Text = claveEditar;
                        txtNombre.Text = dr["Nombre"].ToString();
                        nudCreditos.Value = Convert.ToDecimal(dr["Creditos"]);
                        nudPrioridad.Value = Convert.ToDecimal(dr["Prioridad"]);
                        object prereq = dr["Prerequisito"];

                        if (prereq != DBNull.Value && prereq != null)
                        {
                            string prereqStr = prereq.ToString();
                            int idx = -1;
                            for (int i = 0; i < cboPrereq.Items.Count; i++)
                            {
                                DataRowView drv = cboPrereq.Items[i] as DataRowView;
                                if (drv != null && drv["Clave_Materia"] != DBNull.Value && drv["Clave_Materia"].ToString() == prereqStr)
                                {
                                    idx = i;
                                    break;
                                }
                            }
                            if (idx >= 0)
                                cboPrereq.SelectedIndex = idx;
                            else
                                cboPrereq.SelectedIndex = 0;
                        }
                        else
                        {
                            cboPrereq.SelectedIndex = 0;
                        }
                    }
                    dr.Close();
                }
            }

            // Botones Guardar / Cancelar
            Button btnGuardar = new Button() { Text = "Guardar", Location = new Point(100, y + 40), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelar = new Button() { Text = "Cancelar", Location = new Point(200, y + 40), Size = new Size(80, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.Click += (se, ev) => frm.Close();

            btnGuardar.Click += (se, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtClave.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Clave y nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (txtClave.Text.Length != 5)
                {
                    MessageBox.Show("La clave debe tener exactamente 5 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    SqlCommand cmd;
                    if (claveEditar == null)
                    {
                        cmd = new SqlCommand("INSERT INTO materias (Clave_Materia, Nombre, Creditos, Prioridad, Prerequisito) VALUES (@cla, @nom, @cred, @pri, @pre)", cn);
                        cmd.Parameters.AddWithValue("@cla", txtClave.Text);
                    }
                    else
                    {
                        cmd = new SqlCommand("UPDATE materias SET Nombre=@nom, Creditos=@cred, Prioridad=@pri, Prerequisito=@pre WHERE Clave_Materia=@cla", cn);
                        cmd.Parameters.AddWithValue("@cla", claveEditar);
                    }
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@cred", (int)nudCreditos.Value);
                    cmd.Parameters.AddWithValue("@pri", (int)nudPrioridad.Value);
                    object prereqVal = cboPrereq.SelectedValue;
                    cmd.Parameters.AddWithValue("@pre", (prereqVal == DBNull.Value || prereqVal == null) ? DBNull.Value : prereqVal);
                    cmd.ExecuteNonQuery();
                }
                frm.Close();
                Cargar(txtBuscar.Text);
                MessageBox.Show("Materia guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            frm.Controls.Add(btnGuardar);
            frm.Controls.Add(btnCancelar);
            frm.ShowDialog();
        }

        private void EditarMateria()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una materia para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string clave = dgv.CurrentRow.Cells["Clave"].Value.ToString();
            MostrarFormularioMateria(clave);
        }

        private void EliminarMateria()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una materia para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string clave = dgv.CurrentRow.Cells["Clave"].Value.ToString();
            if (MessageBox.Show($"¿Eliminar materia {clave}?\nSe eliminarán también horarios, calificaciones y relaciones con paquetes.", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    // Eliminar calificaciones que usen esta materia
                    SqlCommand cmd = new SqlCommand("DELETE FROM registro_calificaciones WHERE Clave_materia = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", clave);
                    cmd.ExecuteNonQuery();
                    // Eliminar horarios (horaMaterias)
                    cmd = new SqlCommand("DELETE FROM horaMaterias WHERE Clave_Materia = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", clave);
                    cmd.ExecuteNonQuery();
                    // Eliminar materia
                    cmd = new SqlCommand("DELETE FROM materias WHERE Clave_Materia = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", clave);
                    cmd.ExecuteNonQuery();
                }
                Cargar(txtBuscar.Text);
                MessageBox.Show("Materia eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcHorarios (con formularios dinámicos)
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcHorarios : UcBase
    {
        private DataGridView dgv;
        private TextBox txtBuscar;
        private Button btnBuscar, btnNuevo, btnEditar, btnEliminar;

        public override void Inicializar()
        {
            this.Tag = "Gestión de horarios";
            lblTitulo.Text = "🕐  Horarios";

            btnNuevo = CrearBoton("+ Nuevo");
            btnEditar = CrearBoton("Editar");
            btnEliminar = CrearBoton("Eliminar", peligro: true);
            txtBuscar = CrearBuscador("Buscar materia o clave...");
            btnBuscar = CrearBoton("🔍");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 9, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { txtBuscar, btnBuscar, btnNuevo, btnEditar, btnEliminar });
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            btnBuscar.Click += (s, e) => Cargar(txtBuscar.Text);
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Cargar(txtBuscar.Text); };
            btnNuevo.Click += (s, e) => MostrarFormularioHorario();
            btnEditar.Click += (s, e) => EditarHorario();
            btnEliminar.Click += (s, e) => EliminarHorario();

            Cargar();
        }

        private void Cargar(string filtro = "")
        {
            string sql = @"SELECT h.Clave_Horario AS Clave,
                              m.Nombre AS Materia,
                              ISNULL(CONVERT(VARCHAR,h.Hor_lun,108),'—') AS Lunes,
                              ISNULL(CONVERT(VARCHAR,h.Hor_mar,108),'—') AS Martes,
                              ISNULL(CONVERT(VARCHAR,h.Hor_mie,108),'—') AS Miércoles,
                              ISNULL(CONVERT(VARCHAR,h.Hor_jue,108),'—') AS Jueves,
                              ISNULL(CONVERT(VARCHAR,h.Hor_vie,108),'—') AS Viernes
                       FROM horaMaterias h
                       JOIN materias m ON h.Clave_Materia = m.Clave_Materia";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE m.Nombre LIKE @f OR h.Clave_Horario LIKE @f";
            sql += " ORDER BY m.Nombre";

            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                if (!string.IsNullOrWhiteSpace(filtro))
                    da.SelectCommand.Parameters.AddWithValue("@f", "%" + filtro + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void MostrarFormularioHorario(string claveEditar = null)
        {
            Form frm = new Form();
            frm.Text = claveEditar == null ? "Nuevo Horario" : "Editar Horario";
            frm.Size = new System.Drawing.Size(550, 480);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;

            int y = 20;
            int labelX = 20;
            int fieldX = 150;
            int fieldW = 180;

            // Clave Horario
            Label lblClave = new Label() { Text = "Clave Horario (5 chars):", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtClave = new TextBox() { Location = new Point(fieldX, y - 3), Width = 100 };
            if (claveEditar != null) txtClave.ReadOnly = true;
            frm.Controls.Add(lblClave);
            frm.Controls.Add(txtClave);

            y += 30;
            // Materia
            Label lblMateria = new Label() { Text = "Materia:", Location = new Point(labelX, y), AutoSize = true };
            ComboBox cboMateria = new ComboBox() { Location = new Point(fieldX, y - 3), Width = fieldW, DropDownStyle = ComboBoxStyle.DropDownList };
            // Cargar materias
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter("SELECT Clave_Materia, Nombre FROM materias ORDER BY Nombre", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboMateria.DataSource = dt;
                cboMateria.DisplayMember = "Nombre";
                cboMateria.ValueMember = "Clave_Materia";
            }
            frm.Controls.Add(lblMateria);
            frm.Controls.Add(cboMateria);

            y += 40;
            // Días de la semana con checkbox y hora
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" };
            string[] camposHora = { "Hor_lun", "Hor_mar", "Hor_mie", "Hor_jue", "Hor_vie" };
            CheckBox[] chkDias = new CheckBox[5];
            DateTimePicker[] dtpHora = new DateTimePicker[5];

            for (int i = 0; i < 5; i++)
            {
                chkDias[i] = new CheckBox() { Text = dias[i], Location = new Point(labelX, y), AutoSize = true };
                dtpHora[i] = new DateTimePicker() { Location = new Point(fieldX, y - 3), Format = DateTimePickerFormat.Time, ShowUpDown = true, Width = 90, Enabled = false };
                int idx = i; // closure
                chkDias[i].CheckedChanged += (s, e) => dtpHora[idx].Enabled = chkDias[idx].Checked;
                frm.Controls.Add(chkDias[i]);
                frm.Controls.Add(dtpHora[i]);
                y += 40;
            }

            // Si es edición, cargar datos actuales
            if (claveEditar != null)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    var cmd = new SqlCommand("SELECT Clave_Materia, Hor_lun, Hor_mar, Hor_mie, Hor_jue, Hor_vie FROM horaMaterias WHERE Clave_Horario = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", claveEditar);
                    cn.Open();
                    var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtClave.Text = claveEditar;
                        cboMateria.SelectedValue = dr["Clave_Materia"].ToString();
                        TimeSpan?[] horas = new TimeSpan?[5];
                        horas[0] = dr["Hor_lun"] as TimeSpan?;
                        horas[1] = dr["Hor_mar"] as TimeSpan?;
                        horas[2] = dr["Hor_mie"] as TimeSpan?;
                        horas[3] = dr["Hor_jue"] as TimeSpan?;
                        horas[4] = dr["Hor_vie"] as TimeSpan?;
                        for (int i = 0; i < 5; i++)
                        {
                            if (horas[i].HasValue)
                            {
                                chkDias[i].Checked = true;
                                dtpHora[i].Value = DateTime.Today.Add(horas[i].Value);
                            }
                        }
                    }
                    dr.Close();
                }
            }

            // Botones
            y += 20;
            Button btnGuardar = new Button() { Text = "Guardar", Location = new Point(150, y), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelar = new Button() { Text = "Cancelar", Location = new Point(250, y), Size = new Size(80, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.Click += (se, ev) => frm.Close();

            btnGuardar.Click += (se, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtClave.Text) || txtClave.Text.Length != 5)
                {
                    MessageBox.Show("La clave debe tener exactamente 5 caracteres.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cboMateria.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione una materia.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    SqlCommand cmd;
                    if (claveEditar == null)
                    {
                        cmd = new SqlCommand(@"INSERT INTO horaMaterias (Clave_Horario, Clave_Materia, Hor_lun, Hor_mar, Hor_mie, Hor_jue, Hor_vie)
                                           VALUES (@cla, @mat, @lun, @mar, @mie, @jue, @vie)", cn);
                        cmd.Parameters.AddWithValue("@cla", txtClave.Text);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"UPDATE horaMaterias SET Clave_Materia=@mat, Hor_lun=@lun, Hor_mar=@mar, Hor_mie=@mie, Hor_jue=@jue, Hor_vie=@vie
                                           WHERE Clave_Horario=@cla", cn);
                        cmd.Parameters.AddWithValue("@cla", claveEditar);
                    }
                    cmd.Parameters.AddWithValue("@mat", cboMateria.SelectedValue);
                    cmd.Parameters.AddWithValue("@lun", chkDias[0].Checked ? (object)dtpHora[0].Value.TimeOfDay : DBNull.Value);
                    cmd.Parameters.AddWithValue("@mar", chkDias[1].Checked ? (object)dtpHora[1].Value.TimeOfDay : DBNull.Value);
                    cmd.Parameters.AddWithValue("@mie", chkDias[2].Checked ? (object)dtpHora[2].Value.TimeOfDay : DBNull.Value);
                    cmd.Parameters.AddWithValue("@jue", chkDias[3].Checked ? (object)dtpHora[3].Value.TimeOfDay : DBNull.Value);
                    cmd.Parameters.AddWithValue("@vie", chkDias[4].Checked ? (object)dtpHora[4].Value.TimeOfDay : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
                frm.Close();
                Cargar(txtBuscar.Text);
                MessageBox.Show("Horario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            frm.Controls.Add(btnGuardar);
            frm.Controls.Add(btnCancelar);
            frm.ShowDialog();
        }

        private void EditarHorario()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un horario para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string clave = dgv.CurrentRow.Cells["Clave"].Value.ToString();
            MostrarFormularioHorario(clave);
        }

        private void EliminarHorario()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un horario para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string clave = dgv.CurrentRow.Cells["Clave"].Value.ToString();
            // Verificar si el horario está siendo usado en materia_paquete o maestro_horario
            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM materia_paquete WHERE Clave_Horario = @cla", cn);
                cmd.Parameters.AddWithValue("@cla", clave);
                int countMP = (int)cmd.ExecuteScalar();
                cmd = new SqlCommand("SELECT COUNT(*) FROM maestro_horario WHERE Clave_Horario = @cla", cn);
                cmd.Parameters.AddWithValue("@cla", clave);
                int countMH = (int)cmd.ExecuteScalar();
                if (countMP > 0 || countMH > 0)
                {
                    MessageBox.Show($"No se puede eliminar el horario porque está referenciado en {(countMP > 0 ? "paquetes" : "")} {(countMH > 0 ? "asignaciones de maestro" : "")}.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (MessageBox.Show($"¿Eliminar horario {clave}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM horaMaterias WHERE Clave_Horario = @cla", cn);
                    cmd.Parameters.AddWithValue("@cla", clave);
                    cmd.ExecuteNonQuery();
                }
                Cargar(txtBuscar.Text);
                MessageBox.Show("Horario eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcReinscripcion
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcReinscripcion : UcBase
    {
        private ComboBox cboAlumno;
        private DataGridView dgvPaquetes, dgvMaterias;
        private Button btnGenerar, btnAsignar;

        public override void Inicializar()
        {
            this.Tag = "Reinscripción de alumnos";
            lblTitulo.Text = "🔄  Reinscripción";

            // Combo alumno en top
            var lblAl = new Label
            {
                Text = "Alumno:",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 0, 4, 0)
            };
            cboAlumno = new ComboBox
            {
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            btnGenerar = CrearBoton("Generar paquetes");
            btnAsignar = CrearBoton("Asignar paquete");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 8, 0)
            };
            flow.Controls.AddRange(new Control[]
                { lblAl, cboAlumno, btnGenerar, btnAsignar });
            pnlTop.Controls.Add(flow);

            // Split horizontal
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 280 };
            dgvPaquetes = CrearGrid();
            dgvMaterias = CrearGrid();
            split.Panel1.Controls.Add(dgvPaquetes);
            split.Panel2.Controls.Add(dgvMaterias);
            pnlBody.Controls.Add(split);

            CargarAlumnos();
            cboAlumno.SelectedIndexChanged += (s, e) => CargarPaquetes();
            dgvPaquetes.SelectionChanged += (s, e) => CargarMaterias();
            btnGenerar.Click += (s, e) => GenerarPaquetes();
            btnAsignar.Click += (s, e) => AsignarPaquete();
        }

        private void CargarAlumnos()
        {
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(
                    "SELECT Num_control, Nombre+' '+Apellido_Paterno AS Nombre FROM alumnos ORDER BY Apellido_Paterno", cn);
                var dt = new DataTable();
                da.Fill(dt);
                cboAlumno.DataSource = dt;
                cboAlumno.DisplayMember = "Nombre";
                cboAlumno.ValueMember = "Num_control";
            }
        }

        private void CargarPaquetes()
        {
            if (cboAlumno.SelectedValue == null) return;
            string num = cboAlumno.SelectedValue.ToString();
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(
                    "SELECT Clave_Paquete FROM paquetes WHERE Clave_Paquete LIKE @p", cn);
                da.SelectCommand.Parameters.AddWithValue("@p", num + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgvPaquetes.DataSource = dt;
            }
        }

        private void CargarMaterias()
        {
            if (dgvPaquetes.CurrentRow == null) return;
            string paq = dgvPaquetes.CurrentRow.Cells["Clave_Paquete"].Value.ToString();
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(
                    @"SELECT m.Nombre AS Materia,
                             ISNULL(CONVERT(VARCHAR,h.Hor_lun,108),'—') AS Lunes,
                             ISNULL(CONVERT(VARCHAR,h.Hor_mar,108),'—') AS Martes,
                             ISNULL(CONVERT(VARCHAR,h.Hor_mie,108),'—') AS Miércoles,
                             ISNULL(CONVERT(VARCHAR,h.Hor_jue,108),'—') AS Jueves,
                             ISNULL(CONVERT(VARCHAR,h.Hor_vie,108),'—') AS Viernes
                      FROM materia_paquete mp
                      JOIN horaMaterias h ON mp.Clave_Horario = h.Clave_Horario
                      JOIN materias m     ON h.Clave_Materia  = m.Clave_Materia
                      WHERE mp.Clave_Paquete = @paq", cn);
                da.SelectCommand.Parameters.AddWithValue("@paq", paq);
                var dt = new DataTable();
                da.Fill(dt);
                dgvMaterias.DataSource = dt;
            }
        }

        private void GenerarPaquetes()
        {
            if (cboAlumno.SelectedValue == null) return;
            string num = cboAlumno.SelectedValue.ToString();
            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                var cmd = new SqlCommand("dbo.GenerarPaquetesAlumno", cn)
                { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Num_control", num);
                cmd.ExecuteNonQuery();
            }
            CargarPaquetes();
            MessageBox.Show("Paquetes generados.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AsignarPaquete()
        {
            if (dgvPaquetes.CurrentRow == null || cboAlumno.SelectedValue == null) return;
            string paq = dgvPaquetes.CurrentRow.Cells["Clave_Paquete"].Value.ToString();
            string num = cboAlumno.SelectedValue.ToString();
            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "UPDATE alumnos SET Clave_Paquete=@paq WHERE Num_control=@num", cn);
                cmd.Parameters.AddWithValue("@paq", paq);
                cmd.Parameters.AddWithValue("@num", num);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Paquete asignado.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcMaestros (con formularios dinámicos y asignación de horarios)
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMaestros : UcBase
    {
        private DataGridView dgv;
        private Button btnNuevo, btnEditar, btnBaja, btnAsignarHorario;

        public override void Inicializar()
        {
            this.Tag = "Gestión de maestros";
            lblTitulo.Text = "🏫  Maestros";

            btnNuevo = CrearBoton("+ Nuevo");
            btnEditar = CrearBoton("Editar");
            btnBaja = CrearBoton("Dar de baja", peligro: true);
            btnAsignarHorario = CrearBoton("📅 Asignar horario");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 9, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { btnAsignarHorario, btnNuevo, btnEditar, btnBaja });
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            btnNuevo.Click += (s, e) => MostrarFormularioMaestro();
            btnEditar.Click += (s, e) => EditarMaestro();
            btnBaja.Click += (s, e) => DarBajaMaestro();
            btnAsignarHorario.Click += (s, e) => AsignarHorario();

            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT Num_empleado AS [Num. Empleado], Nombre,
                              Apellido_Paterno AS [Ap. Paterno],
                              Apellido_Materno AS [Ap. Materno],
                              Email, Especialidad,
                              CASE Activo WHEN 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
                       FROM maestros ORDER BY Apellido_Paterno";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        // ==================== NUEVO / EDITAR (formulario dinámico) ====================
        private void MostrarFormularioMaestro(string numEmpleadoEditar = null)
        {
            Form frm = new Form();
            frm.Text = numEmpleadoEditar == null ? "Nuevo Maestro" : "Editar Maestro";
            frm.Size = new System.Drawing.Size(480, 420);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;

            int y = 20;
            int labelX = 20;
            int fieldX = 140;
            int fieldW = 280;

            // Número de empleado
            Label lblNum = new Label() { Text = "Número de empleado:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtNum = new TextBox() { Location = new Point(fieldX, y - 3), Width = 150 };
            if (numEmpleadoEditar != null) txtNum.ReadOnly = true;
            frm.Controls.Add(lblNum);
            frm.Controls.Add(txtNum);

            y += 30;
            Label lblNombre = new Label() { Text = "Nombre:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtNombre = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblNombre);
            frm.Controls.Add(txtNombre);

            y += 30;
            Label lblApPat = new Label() { Text = "Apellido Paterno:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtApPat = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblApPat);
            frm.Controls.Add(txtApPat);

            y += 30;
            Label lblApMat = new Label() { Text = "Apellido Materno:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtApMat = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblApMat);
            frm.Controls.Add(txtApMat);

            y += 30;
            Label lblEmail = new Label() { Text = "Email:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtEmail = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblEmail);
            frm.Controls.Add(txtEmail);

            y += 30;
            Label lblEspecialidad = new Label() { Text = "Especialidad:", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtEspecialidad = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW };
            frm.Controls.Add(lblEspecialidad);
            frm.Controls.Add(txtEspecialidad);

            y += 30;
            Label lblPass = new Label() { Text = "Contraseña (hash):", Location = new Point(labelX, y), AutoSize = true };
            TextBox txtPass = new TextBox() { Location = new Point(fieldX, y - 3), Width = fieldW, Text = "123456" };
            frm.Controls.Add(lblPass);
            frm.Controls.Add(txtPass);

            // Si es edición, cargar datos
            if (numEmpleadoEditar != null)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    var cmd = new SqlCommand("SELECT Num_empleado, Nombre, Apellido_Paterno, Apellido_Materno, Email, Especialidad, Password_hash FROM maestros WHERE Num_empleado = @e", cn);
                    cmd.Parameters.AddWithValue("@e", numEmpleadoEditar);
                    cn.Open();
                    var dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        txtNum.Text = dr["Num_empleado"].ToString();
                        txtNombre.Text = dr["Nombre"].ToString();
                        txtApPat.Text = dr["Apellido_Paterno"].ToString();
                        txtApMat.Text = dr["Apellido_Materno"].ToString();
                        txtEmail.Text = dr["Email"].ToString();
                        txtEspecialidad.Text = dr["Especialidad"].ToString();
                        txtPass.Text = dr["Password_hash"].ToString();
                    }
                    dr.Close();
                }
            }

            // Botones
            Button btnGuardar = new Button() { Text = "Guardar", Location = new Point(140, y + 40), Size = new Size(80, 30), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelar = new Button() { Text = "Cancelar", Location = new Point(240, y + 40), Size = new Size(80, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.Click += (se, ev) => frm.Close();

            btnGuardar.Click += (se, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtNum.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("Número de empleado y nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    SqlCommand cmd;
                    if (numEmpleadoEditar == null)
                    {
                        cmd = new SqlCommand(@"INSERT INTO maestros (Num_empleado, Nombre, Apellido_Paterno, Apellido_Materno, Email, Especialidad, Activo, Password_hash)
                                           VALUES (@num, @nom, @apPat, @apMat, @email, @esp, 1, @pass)", cn);
                        cmd.Parameters.AddWithValue("@num", txtNum.Text);
                    }
                    else
                    {
                        cmd = new SqlCommand(@"UPDATE maestros SET Nombre=@nom, Apellido_Paterno=@apPat, Apellido_Materno=@apMat,
                                           Email=@email, Especialidad=@esp, Password_hash=@pass
                                           WHERE Num_empleado = @num", cn);
                        cmd.Parameters.AddWithValue("@num", numEmpleadoEditar);
                    }
                    cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@apPat", txtApPat.Text);
                    cmd.Parameters.AddWithValue("@apMat", txtApMat.Text);
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@esp", txtEspecialidad.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPass.Text);
                    cmd.ExecuteNonQuery();
                }
                frm.Close();
                Cargar();
                MessageBox.Show("Maestro guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            frm.Controls.Add(btnGuardar);
            frm.Controls.Add(btnCancelar);
            frm.ShowDialog();
        }

        private void EditarMaestro()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un maestro para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string num = dgv.CurrentRow.Cells["Num. Empleado"].Value.ToString();
            MostrarFormularioMaestro(num);
        }

        private void DarBajaMaestro()
        {
            if (dgv.CurrentRow == null) return;
            string num = dgv.CurrentRow.Cells["Num. Empleado"].Value.ToString();
            string estado = dgv.CurrentRow.Cells["Estado"].Value.ToString();
            if (estado == "Inactivo")
            {
                MessageBox.Show("El maestro ya está inactivo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"¿Dar de baja al maestro {num}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var cn = new SqlConnection(Conn))
                {
                    cn.Open();
                    var cmd = new SqlCommand("UPDATE maestros SET Activo = 0 WHERE Num_empleado = @e", cn);
                    cmd.Parameters.AddWithValue("@e", num);
                    cmd.ExecuteNonQuery();
                }
                Cargar();
                MessageBox.Show("Maestro dado de baja.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== ASIGNAR HORARIO (procedimiento almacenado) ====================
        private void AsignarHorario()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un maestro primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string numEmpleado = dgv.CurrentRow.Cells["Num. Empleado"].Value.ToString();

            Form frm = new Form();
            frm.Text = "Asignar horario a " + numEmpleado;
            frm.Size = new System.Drawing.Size(400, 250);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.MaximizeBox = false;

            Label lblHorario = new Label() { Text = "Horario (clave):", Location = new System.Drawing.Point(20, 20), AutoSize = true };
            ComboBox cboHorario = new ComboBox() { Location = new System.Drawing.Point(150, 17), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            Label lblPeriodo = new Label() { Text = "Período:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
            TextBox txtPeriodo = new TextBox() { Location = new System.Drawing.Point(150, 57), Width = 150, Text = "Enero-Junio 2025" };
            Label lblAnio = new Label() { Text = "Año:", Location = new System.Drawing.Point(20, 100), AutoSize = true };
            NumericUpDown nudAnio = new NumericUpDown() { Location = new System.Drawing.Point(150, 97), Width = 80, Minimum = 2000, Maximum = 2030, Value = 2025 };

            Button btnGuardar = new Button() { Text = "Guardar", Location = new System.Drawing.Point(80, 150), Size = new System.Drawing.Size(80, 30), BackColor = Color.FromArgb(0, 128, 128), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            Button btnCancelar = new Button() { Text = "Cancelar", Location = new System.Drawing.Point(180, 150), Size = new System.Drawing.Size(80, 30), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancelar.Click += (s, ev) => frm.Close();

            // Cargar horarios disponibles (que no estén ya asignados al maestro en el mismo período)
            using (var cn = new SqlConnection(Conn))
            {
                string sql = @"SELECT h.Clave_Horario, m.Nombre AS Materia
                           FROM horaMaterias h
                           JOIN materias m ON h.Clave_Materia = m.Clave_Materia
                           WHERE h.Clave_Horario NOT IN (
                               SELECT Clave_Horario FROM maestro_horario WHERE Num_empleado = @e
                           )
                           ORDER BY m.Nombre";
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@e", numEmpleado);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboHorario.DataSource = dt;
                cboHorario.DisplayMember = "Materia";
                cboHorario.ValueMember = "Clave_Horario";
            }

            btnGuardar.Click += (s, ev) =>
            {
                if (cboHorario.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un horario.");
                    return;
                }
                string horario = cboHorario.SelectedValue.ToString();
                string periodo = txtPeriodo.Text.Trim();
                int anio = (int)nudAnio.Value;

                try
                {
                    using (var cn = new SqlConnection(Conn))
                    {
                        cn.Open();
                        SqlCommand cmd = new SqlCommand("AsignarMaestroAHorario", cn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Num_empleado", numEmpleado);
                        cmd.Parameters.AddWithValue("@Clave_Horario", horario);
                        cmd.Parameters.AddWithValue("@Periodo", periodo);
                        cmd.Parameters.AddWithValue("@Anio", anio);
                        cmd.Parameters.AddWithValue("@Sobrescribir", 0);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Horario asignado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            frm.Controls.AddRange(new Control[] { lblHorario, cboHorario, lblPeriodo, txtPeriodo, lblAnio, nudAnio, btnGuardar, btnCancelar });
            frm.ShowDialog();
        }
    }
    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcReportes (versión extendida con 7 reportes)
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcReportes : UcBase
    {
        private DataGridView dgv;
        private ComboBox cboTipo;
        private Button btnEjecutar;
        private Label lblTituloReporte;

        public override void Inicializar()
        {
            this.Tag = "Consultas y reportes";
            lblTitulo.Text = "📊  Reportes y consultas";

            // Combo de tipos de reporte
            cboTipo = new ComboBox
            {
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cboTipo.Items.AddRange(new[]
            {
            "1. Materias con prioridad 1",
            "2. Alumnos inscritos por semestre",
            "3. Materias sin prerequisito",
            "4. Alumnos sin paquete asignado",
            "5. Maestros activos",
            "6. Horarios asignados a maestros",
            "7. Alumnos en materias (por materia)"
        });
            cboTipo.SelectedIndex = 0;

            btnEjecutar = CrearBoton("▶ Ejecutar");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { cboTipo, btnEjecutar });
            pnlTop.Controls.Add(flow);

            // Etiqueta para mostrar el título del reporte actual
            lblTituloReporte = new Label
            {
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 77, 77),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            pnlBody.Controls.Add(lblTituloReporte);

            dgv = CrearGrid();
            dgv.Dock = DockStyle.Fill;
            pnlBody.Controls.Add(dgv);

            btnEjecutar.Click += (s, e) => EjecutarConsulta();
        }

        private void EjecutarConsulta()
        {
            string sql = "";
            string titulo = "";

            switch (cboTipo.SelectedIndex)
            {
                case 0:
                    sql = @"
                    SELECT Clave_Materia, Nombre, Creditos 
                    FROM materias 
                    WHERE Prioridad = 1 
                    ORDER BY Creditos DESC";
                    titulo = "📌 Materias con prioridad 1 (más urgentes)";
                    break;

                case 1:
                    sql = @"
                    SELECT Semestre, COUNT(*) AS TotalAlumnos 
                    FROM alumnos 
                    GROUP BY Semestre 
                    ORDER BY Semestre";
                    titulo = "👥 Alumnos inscritos por semestre";
                    break;

                case 2:
                    sql = @"
                    SELECT Clave_Materia, Nombre, Creditos 
                    FROM materias 
                    WHERE Prerequisito IS NULL 
                    ORDER BY Nombre";
                    titulo = "📖 Materias sin prerequisito";
                    break;

                case 3:
                    sql = @"
                    SELECT Num_control, Nombre, Apellido_Paterno, Semestre 
                    FROM alumnos 
                    WHERE Clave_Paquete IS NULL 
                    ORDER BY Apellido_Paterno";
                    titulo = "⚠️ Alumnos sin paquete asignado";
                    break;

                case 4:
                    sql = @"
                    SELECT Num_empleado, Nombre, Apellido_Paterno, Email, Especialidad 
                    FROM maestros 
                    WHERE Activo = 1 
                    ORDER BY Apellido_Paterno";
                    titulo = "👨‍🏫 Maestros activos";
                    break;

                case 5:
                    sql = @"
                    SELECT m.Num_empleado AS [Clave Maestro], 
                           m.Nombre + ' ' + m.Apellido_Paterno AS Maestro,
                           h.Clave_Horario AS [Clave Horario],
                           mat.Nombre AS Materia,
                           mh.Periodo, mh.Anio,
                           ISNULL(CONVERT(VARCHAR, h.Hor_lun, 108), '—') AS Lunes,
                           ISNULL(CONVERT(VARCHAR, h.Hor_mar, 108), '—') AS Martes,
                           ISNULL(CONVERT(VARCHAR, h.Hor_mie, 108), '—') AS Miércoles,
                           ISNULL(CONVERT(VARCHAR, h.Hor_jue, 108), '—') AS Jueves,
                           ISNULL(CONVERT(VARCHAR, h.Hor_vie, 108), '—') AS Viernes
                    FROM maestro_horario mh
                    JOIN maestros m ON mh.Num_empleado = m.Num_empleado
                    JOIN horaMaterias h ON mh.Clave_Horario = h.Clave_Horario
                    JOIN materias mat ON h.Clave_Materia = mat.Clave_Materia
                    ORDER BY m.Apellido_Paterno, h.Clave_Horario";
                    titulo = "📅 Horarios asignados a maestros (detalle de grupos)";
                    break;

                case 6:
                    // Alumnos en materias: muestra por materia los alumnos inscritos en algún paquete que contenga esa materia
                    sql = @"
                    SELECT mat.Nombre AS Materia,
                           a.Num_control AS Matrícula,
                           a.Nombre + ' ' + a.Apellido_Paterno AS Alumno,
                           a.Semestre,
                           p.Clave_Paquete AS Paquete
                    FROM materia_paquete mp
                    JOIN horaMaterias h ON mp.Clave_Horario = h.Clave_Horario
                    JOIN materias mat ON h.Clave_Materia = mat.Clave_Materia
                    JOIN paquetes p ON mp.Clave_Paquete = p.Clave_Paquete
                    JOIN alumnos a ON a.Clave_Paquete = p.Clave_Paquete
                    ORDER BY mat.Nombre, a.Apellido_Paterno";
                    titulo = "🎓 Alumnos inscritos en materias (a través de paquetes asignados)";
                    break;

                default:
                    return;
            }

            lblTituloReporte.Text = titulo;
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }
    }
    // ═══════════════════════════════════════════════════════════════════════════
    //  ADMIN — UcAdminUsuarios
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcAdminUsuarios : UcBase
    {
        private DataGridView dgv;
        private ComboBox cboRolFiltro;

        public override void Inicializar()
        {
            this.Tag = "Administración de usuarios";
            lblTitulo.Text = "🔐  Usuarios y accesos";

            var lblF = new Label
            {
                Text = "Filtrar:",
                ForeColor = Color.White,
                AutoSize = true,
                Font = new Font("Segoe UI", 9f),
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft
            };
            cboRolFiltro = new ComboBox
            {
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cboRolFiltro.Items.AddRange(new[] { "Todos", "Admin", "Maestro", "Alumno" });
            cboRolFiltro.SelectedIndex = 0;

            var btnBloquear = CrearBoton("Bloquear/Activar");
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 8, 0)
            };
            flow.Controls.AddRange(new Control[] { lblF, cboRolFiltro, btnBloquear });
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            cboRolFiltro.SelectedIndexChanged += (s, e) => Cargar();
            btnBloquear.Click += (s, e) => ToggleActivo();
            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT Username, Rol, Id_referencia,
                                  CASE Activo WHEN 1 THEN 'Activo' ELSE 'Bloqueado' END AS Estado,
                                  Ultimo_acceso AS [Último acceso]
                           FROM usuarios";
            string rol = cboRolFiltro.SelectedItem?.ToString() ?? "Todos";
            if (rol != "Todos") sql += " WHERE Rol = @r";
            sql += " ORDER BY Rol, Username";

            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                if (rol != "Todos") da.SelectCommand.Parameters.AddWithValue("@r", rol);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void ToggleActivo()
        {
            if (dgv.CurrentRow == null) return;
            string user = dgv.CurrentRow.Cells["Username"].Value.ToString();
            string estado = dgv.CurrentRow.Cells["Estado"].Value.ToString();
            int nuevo = estado == "Activo" ? 0 : 1;
            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "UPDATE usuarios SET Activo=@a WHERE Username=@u", cn);
                cmd.Parameters.AddWithValue("@a", nuevo);
                cmd.Parameters.AddWithValue("@u", user);
                cmd.ExecuteNonQuery();
            }
            Cargar();
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MAESTRO — UcMiHorarioMaestro
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMiHorarioMaestro : UcBase
    {
        private DataGridView dgv;

        public override void Inicializar()
        {
            this.Tag = "Mi horario de clases";
            lblTitulo.Text = "📅  Mi horario de clases";
            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);
            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT mat.Nombre AS Materia,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_lun,108),'—') AS Lunes,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_mar,108),'—') AS Martes,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_mie,108),'—') AS Miércoles,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_jue,108),'—') AS Jueves,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_vie,108),'—') AS Viernes,
                                  mh.Periodo, mh.Anio
                           FROM maestro_horario mh
                           JOIN horaMaterias h ON mh.Clave_Horario = h.Clave_Horario
                           JOIN materias mat   ON h.Clave_Materia  = mat.Clave_Materia
                           WHERE mh.Num_empleado = @e
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@e", NumEmpleado ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MAESTRO — UcMisGrupos
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMisGrupos : UcBase
    {
        private DataGridView dgvGrupos, dgvAlumnos;

        public override void Inicializar()
        {
            this.Tag = "Mis grupos";
            lblTitulo.Text = "👥  Mis grupos";

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 320 };
            dgvGrupos = CrearGrid();
            dgvAlumnos = CrearGrid();
            split.Panel1.Controls.Add(dgvGrupos);
            split.Panel2.Controls.Add(dgvAlumnos);
            pnlBody.Controls.Add(split);

            dgvGrupos.SelectionChanged += (s, e) => CargarAlumnos();
            CargarGrupos();
        }

        private void CargarGrupos()
        {
            string sql = @"SELECT DISTINCT mat.Nombre AS Materia, h.Clave_Horario AS Grupo,
                                  mh.Periodo, mh.Anio
                           FROM maestro_horario mh
                           JOIN horaMaterias h ON mh.Clave_Horario = h.Clave_Horario
                           JOIN materias mat   ON h.Clave_Materia  = mat.Clave_Materia
                           WHERE mh.Num_empleado = @e
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@e", NumEmpleado ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgvGrupos.DataSource = dt;
            }
        }

        private void CargarAlumnos()
        {
            if (dgvGrupos.CurrentRow == null) return;
            string grupo = dgvGrupos.CurrentRow.Cells["Grupo"].Value.ToString();
            string sql = @"SELECT DISTINCT a.Num_control AS Matrícula,
                                  a.Nombre, a.Apellido_Paterno AS [Ap. Paterno],
                                  a.Semestre
                           FROM alumnos a
                           JOIN paquetes p      ON a.Clave_Paquete  = p.Clave_Paquete
                           JOIN materia_paquete mp ON p.Clave_Paquete = mp.Clave_Paquete
                           WHERE mp.Clave_Horario = @g
                           ORDER BY a.Apellido_Paterno";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@g", grupo);
                var dt = new DataTable();
                da.Fill(dt);
                dgvAlumnos.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MAESTRO — UcCapturaCalifsM
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcCapturaCalifsM : UcBase
    {
        private DataGridView dgv;
        private ComboBox cboGrupo, cboParcial;
        private Button btnCargar, btnGuardar;

        public override void Inicializar()
        {
            this.Tag = "Captura de calificaciones";
            lblTitulo.Text = "✏️  Captura de calificaciones";

            cboGrupo = new ComboBox
            {
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cboParcial = new ComboBox
            {
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cboParcial.Items.AddRange(new[] { "Primer parcial", "Segundo parcial", "Final" });
            cboParcial.SelectedIndex = 0;
            btnCargar = CrearBoton("Cargar");
            btnGuardar = CrearBoton("💾 Guardar todo");

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 8, 0)
            };
            flow.Controls.AddRange(new Control[]
                { cboGrupo, cboParcial, btnCargar, btnGuardar });
            pnlTop.Controls.Add(flow);

            // Grid editable
            dgv = CrearGrid();
            dgv.ReadOnly = false;
            dgv.EditMode = DataGridViewEditMode.EditOnEnter;
            pnlBody.Controls.Add(dgv);

            CargarGrupos();
            btnCargar.Click += (s, e) => CargarAlumnos();
            btnGuardar.Click += (s, e) => GuardarCalifs();
        }

        private void CargarGrupos()
        {
            string sql = @"SELECT DISTINCT h.Clave_Horario AS Grupo, mat.Nombre AS Materia
                           FROM maestro_horario mh
                           JOIN horaMaterias h ON mh.Clave_Horario = h.Clave_Horario
                           JOIN materias mat   ON h.Clave_Materia  = mat.Clave_Materia
                           WHERE mh.Num_empleado = @e";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@e", NumEmpleado ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                cboGrupo.DataSource = dt;
                cboGrupo.DisplayMember = "Materia";
                cboGrupo.ValueMember = "Grupo";
            }
        }

        private void CargarAlumnos()
        {
            if (cboGrupo.SelectedValue == null) return;
            string grupo = cboGrupo.SelectedValue.ToString();
            string sql = @"SELECT a.Num_control AS Matrícula,
                                  a.Nombre + ' ' + a.Apellido_Paterno AS Alumno,
                                  ISNULL(rc.Calificacion, 0) AS Calificación
                           FROM alumnos a
                           JOIN paquetes p      ON a.Clave_Paquete = p.Clave_Paquete
                           JOIN materia_paquete mp ON p.Clave_Paquete = mp.Clave_Paquete
                           JOIN horaMaterias h  ON mp.Clave_Horario = h.Clave_Horario
                           LEFT JOIN registro_calificaciones rc
                               ON rc.Num_control = a.Num_control
                              AND rc.Clave_materia = h.Clave_Materia
                           WHERE mp.Clave_Horario = @g
                           ORDER BY a.Apellido_Paterno";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@g", grupo);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("Matrícula")) dgv.Columns["Matrícula"].ReadOnly = true;
                if (dgv.Columns.Contains("Alumno")) dgv.Columns["Alumno"].ReadOnly = true;
            }
        }

        private void GuardarCalifs()
        {
            if (cboGrupo.SelectedValue == null) return;
            string grupo = cboGrupo.SelectedValue.ToString();
            // Obtener clave de materia del horario
            string claveMat = "";
            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                var cmd = new SqlCommand(
                    "SELECT Clave_Materia FROM horaMaterias WHERE Clave_Horario=@g", cn);
                cmd.Parameters.AddWithValue("@g", grupo);
                claveMat = cmd.ExecuteScalar()?.ToString() ?? "";
            }
            if (string.IsNullOrEmpty(claveMat)) return;

            using (var cn = new SqlConnection(Conn))
            {
                cn.Open();
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    string num = row.Cells["Matrícula"].Value.ToString();
                    if (!int.TryParse(row.Cells["Calificación"].Value?.ToString(), out int cal)) continue;

                    var cmd = new SqlCommand(
                        @"IF EXISTS (SELECT 1 FROM registro_calificaciones
                                    WHERE Num_control=@n AND Clave_materia=@m)
                              UPDATE registro_calificaciones
                                 SET Calificacion=@c, Tipo_acred=CASE WHEN @c>=60 THEN 3 ELSE 2 END
                               WHERE Num_control=@n AND Clave_materia=@m
                          ELSE
                              INSERT INTO registro_calificaciones
                                (Num_control, Clave_materia, Calificacion, Tipo_acred)
                              VALUES (@n, @m, @c, CASE WHEN @c>=60 THEN 3 ELSE 2 END)", cn);
                    cmd.Parameters.AddWithValue("@n", num);
                    cmd.Parameters.AddWithValue("@m", claveMat);
                    cmd.Parameters.AddWithValue("@c", cal);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Calificaciones guardadas.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  MAESTRO — UcReportesMaestro
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcReportesMaestro : UcBase
    {
        private DataGridView dgv;
        public override void Inicializar()
        {
            this.Tag = "Reportes del grupo";
            lblTitulo.Text = "📊  Reportes del grupo";
            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);

            string sql = @"SELECT a.Num_control, a.Nombre+' '+a.Apellido_Paterno AS Alumno,
                                  AVG(CAST(rc.Calificacion AS FLOAT)) AS Promedio,
                                  COUNT(rc.Clave_materia) AS [Materias calificadas]
                           FROM alumnos a
                           LEFT JOIN registro_calificaciones rc ON rc.Num_control = a.Num_control
                           GROUP BY a.Num_control, a.Nombre, a.Apellido_Paterno
                           ORDER BY Promedio DESC";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ALUMNO — UcMiHorarioAlumno
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMiHorarioAlumno : UcBase
    {
        private DataGridView dgv;
        public override void Inicializar()
        {
            this.Tag = "Mi horario";
            lblTitulo.Text = "📅  Mi horario del semestre";
            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);
            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT mat.Nombre AS Materia,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_lun,108),'—') AS Lunes,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_mar,108),'—') AS Martes,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_mie,108),'—') AS Miércoles,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_jue,108),'—') AS Jueves,
                                  ISNULL(CONVERT(VARCHAR,h.Hor_vie,108),'—') AS Viernes,
                                  mat.Creditos AS Créditos
                           FROM alumnos a
                           JOIN paquetes p        ON a.Clave_Paquete  = p.Clave_Paquete
                           JOIN materia_paquete mp ON p.Clave_Paquete = mp.Clave_Paquete
                           JOIN horaMaterias h     ON mp.Clave_Horario = h.Clave_Horario
                           JOIN materias mat       ON h.Clave_Materia  = mat.Clave_Materia
                           WHERE a.Num_control = @n
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@n", NumControl ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ALUMNO — UcMisCalifs
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMisCalifs : UcBase
    {
        private DataGridView dgv;
        private Label lblPromedio;

        public override void Inicializar()
        {
            this.Tag = "Mis calificaciones";
            lblTitulo.Text = "📋  Mis calificaciones del semestre";

            lblPromedio = new Label
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 16, 0)
            };
            pnlTop.Controls.Add(lblPromedio);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);
            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT mat.Nombre AS Materia,
                                  rc.Calificacion AS Calificación,
                                  CASE rc.Tipo_acred
                                      WHEN 3 THEN 'Aprobada'
                                      WHEN 2 THEN 'Reprobada'
                                      ELSE 'Pendiente'
                                  END AS Estado
                           FROM alumnos a
                           JOIN paquetes p        ON a.Clave_Paquete  = p.Clave_Paquete
                           JOIN materia_paquete mp ON p.Clave_Paquete = mp.Clave_Paquete
                           JOIN horaMaterias h     ON mp.Clave_Horario = h.Clave_Horario
                           JOIN materias mat       ON h.Clave_Materia  = mat.Clave_Materia
                           LEFT JOIN registro_calificaciones rc
                               ON rc.Num_control = a.Num_control
                              AND rc.Clave_materia = mat.Clave_Materia
                           WHERE a.Num_control = @n
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@n", NumControl ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;

                // Calcular promedio
                double suma = 0; int count = 0;
                foreach (DataRow row in dt.Rows)
                    if (row["Calificación"] != DBNull.Value)
                    { suma += Convert.ToDouble(row["Calificación"]); count++; }
                lblPromedio.Text = count > 0
                    ? $"Promedio: {suma / count:F1}"
                    : "Sin calificaciones";
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ALUMNO — UcHistorial
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcHistorial : UcBase
    {
        private DataGridView dgv;
        public override void Inicializar()
        {
            this.Tag = "Historial académico";
            lblTitulo.Text = "📁  Historial académico";
            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);
            Cargar();
        }

        private void Cargar()
        {
            string sql = @"SELECT mat.Nombre AS Materia, mat.Creditos AS Créditos,
                                  rc.Calificacion AS Calificación,
                                  CASE rc.Tipo_acred
                                      WHEN 3 THEN 'Aprobada'
                                      WHEN 2 THEN 'Reprobada'
                                      WHEN 1 THEN 'No cursada'
                                      ELSE '—'
                                  END AS Estado
                           FROM registro_calificaciones rc
                           JOIN materias mat ON rc.Clave_materia = mat.Clave_Materia
                           WHERE rc.Num_control = @n
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@n", NumControl ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ALUMNO — UcMisPaquetes
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcMisPaquetes : UcBase
    {
        private DataGridView dgvPaq, dgvMat;
        public override void Inicializar()
        {
            this.Tag = "Mis paquetes disponibles";
            lblTitulo.Text = "📦  Mis paquetes";

            var split = new SplitContainer
            { Dock = DockStyle.Fill, SplitterDistance = 220 };
            dgvPaq = CrearGrid();
            dgvMat = CrearGrid();
            split.Panel1.Controls.Add(dgvPaq);
            split.Panel2.Controls.Add(dgvMat);
            pnlBody.Controls.Add(split);

            dgvPaq.SelectionChanged += (s, e) => CargarMaterias();
            CargarPaquetes();
        }

        private void CargarPaquetes()
        {
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(
                    "SELECT Clave_Paquete FROM paquetes WHERE Clave_Paquete LIKE @n", cn);
                da.SelectCommand.Parameters.AddWithValue("@n", (NumControl ?? "") + "%");
                var dt = new DataTable();
                da.Fill(dt);
                dgvPaq.DataSource = dt;
            }
        }

        private void CargarMaterias()
        {
            if (dgvPaq.CurrentRow == null) return;
            string paq = dgvPaq.CurrentRow.Cells["Clave_Paquete"].Value.ToString();
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(
                    @"SELECT mat.Nombre AS Materia,
                             ISNULL(CONVERT(VARCHAR,h.Hor_lun,108),'—') AS Lunes,
                             ISNULL(CONVERT(VARCHAR,h.Hor_mar,108),'—') AS Martes,
                             ISNULL(CONVERT(VARCHAR,h.Hor_mie,108),'—') AS Miércoles,
                             ISNULL(CONVERT(VARCHAR,h.Hor_jue,108),'—') AS Jueves,
                             ISNULL(CONVERT(VARCHAR,h.Hor_vie,108),'—') AS Viernes
                      FROM materia_paquete mp
                      JOIN horaMaterias h ON mp.Clave_Horario = h.Clave_Horario
                      JOIN materias mat   ON h.Clave_Materia  = mat.Clave_Materia
                      WHERE mp.Clave_Paquete = @paq", cn);
                da.SelectCommand.Parameters.AddWithValue("@paq", paq);
                var dt = new DataTable();
                da.Fill(dt);
                dgvMat.DataSource = dt;
            }
        }
    }

    // ═══════════════════════════════════════════════════════════════════════════
    //  ALUMNO — UcReporteAlumno
    // ═══════════════════════════════════════════════════════════════════════════
    public class UcReporteAlumno : UcBase
    {
        private DataGridView dgv;
        private Button btnImprimir;

        public override void Inicializar()
        {
            this.Tag = "Reporte de calificaciones";
            lblTitulo.Text = "🖨️  Reporte de calificaciones";

            btnImprimir = CrearBoton("🖨️ Imprimir / PDF");
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 9, 8, 0)
            };
            flow.Controls.Add(btnImprimir);
            pnlTop.Controls.Add(flow);

            dgv = CrearGrid();
            pnlBody.Controls.Add(dgv);
            Cargar();
            btnImprimir.Click += (s, e) => Imprimir();
        }

        private void Cargar()
        {
            string sql = @"SELECT mat.Clave_Materia AS Clave, mat.Nombre AS Materia,
                                  mat.Creditos AS Créditos,
                                  rc.Calificacion AS Calificación,
                                  CASE rc.Tipo_acred
                                      WHEN 3 THEN 'Aprobada'
                                      WHEN 2 THEN 'Reprobada'
                                      ELSE 'Pendiente'
                                  END AS Estado
                           FROM registro_calificaciones rc
                           JOIN materias mat ON rc.Clave_materia = mat.Clave_Materia
                           WHERE rc.Num_control = @n
                           ORDER BY mat.Nombre";
            using (var cn = new SqlConnection(Conn))
            {
                var da = new SqlDataAdapter(sql, cn);
                da.SelectCommand.Parameters.AddWithValue("@n", NumControl ?? "");
                var dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private void Imprimir()
        {
            var pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                var g = ev.Graphics;
                int x = 30, y = 40;
                g.DrawString("Reporte de Calificaciones",
                    new Font("Segoe UI", 14f, FontStyle.Bold),
                    new SolidBrush(Color.FromArgb(0, 109, 109)), x, y);
                y += 30;
                g.DrawString($"Matrícula: {NumControl}   Fecha: {DateTime.Now:dd/MM/yyyy}",
                    new Font("Segoe UI", 9f), Brushes.Gray, x, y);
                y += 20;
                g.DrawLine(Pens.Teal, x, y, 750, y);
                y += 10;

                string[] cols = { "Clave", "Materia", "Créditos", "Calificación", "Estado" };
                int[] widths = { 60, 220, 70, 90, 90 };
                int cx = x;
                foreach (var (col, w) in System.Linq.Enumerable.Zip(cols, widths, (a, b) => (a, b)))
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(224, 242, 241)), cx, y, w, 18);
                    g.DrawString(col, new Font("Segoe UI", 8f, FontStyle.Bold),
                        new SolidBrush(Color.FromArgb(0, 77, 77)), cx + 2, y + 2);
                    cx += w;
                }
                y += 20;

                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    cx = x;
                    object[] vals = { row.Cells[0].Value, row.Cells[1].Value,
                                      row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value };
                    foreach (var (v, w) in System.Linq.Enumerable.Zip(vals, widths, (a, b) => (a, b)))
                    {
                        g.DrawString(v?.ToString() ?? "",
                            new Font("Segoe UI", 8f), Brushes.Black, cx + 2, y + 1);
                        cx += w;
                    }
                    y += 16;
                }
            };
            new System.Windows.Forms.PrintPreviewDialog { Document = pd }.ShowDialog();
        }
    }
}
