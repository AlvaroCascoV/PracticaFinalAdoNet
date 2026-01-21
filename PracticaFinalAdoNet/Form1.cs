using PracticaFinalAdoNet.Models;
using PracticaFinalAdoNet.Repositories;

namespace PracticaFinalAdoNet
{
    public partial class Form1 : Form
    {
        RepositoryDepartamentosEmpleados repo;
        public Form1()
        {
            InitializeComponent();
            this.repo = new RepositoryDepartamentosEmpleados();
            this.LoadDepartamentosAsync();
        }

        public async Task LoadDepartamentosAsync()
        {
            List<string> departamentos = await this.repo.GetDepartamentosAsync();
            this.cmbDepartamentos.Items.Clear();
            foreach (var departamento in departamentos)
            {
                this.cmbDepartamentos.Items.Add(departamento);
            }
        }
        public async Task LoadDepartamentoAsync()
        {
            string nombreDepartamento = this.cmbDepartamentos.SelectedItem.ToString();
            Departamento departamento = await this.repo.GetDepartamentoAsync(nombreDepartamento);
            this.txtId.Text = departamento.IdDepartamento.ToString();
            this.txtNombre.Text = departamento.DNombre;
            this.txtLocalidad.Text = departamento.Localidad;
        }

        public async Task InsertDepartamentoAsync()
        {
            int deptno = int.Parse(this.txtId.Text);
            string dnombre = this.txtNombre.Text;
            string loc = this.txtLocalidad.Text;
            await this.repo.InsertDepartamentoAsync(deptno, dnombre, loc);
            MessageBox.Show("Departamento insertado correctamente.");
            await this.LoadDepartamentosAsync();
        }

        public async Task LoadEmpleadosAsync()
        {
            this.lstEmpleados.Items.Clear();
            int deptno = int.Parse(this.txtId.Text);
            List<Empleado> empleados = await this.repo.GetEmpleadosDepartamentoAsync(deptno);
            foreach (Empleado empleado in empleados)
            {
                string linea = empleado.IdEmpleado + " - " + empleado.Apellido + " - " + empleado.Salario + "€";
                this.lstEmpleados.Items.Add(linea);
            }
        }

        public async Task LoadEmpleadoIdAsync()
        {
            string empleadoSeleccionado = this.lstEmpleados.SelectedItem.ToString();
            string[] partes = empleadoSeleccionado.Split(" - ");
            int empno = int.Parse(partes[0]);
            Empleado empleado = await this.repo.GetEmpleadoIdAsync(empno);
            this.txtApellido.Text = empleado.Apellido;
            this.txtOficio.Text = empleado.Oficio;
            this.txtSalario.Text = empleado.Salario.ToString();
        }

        public async Task UpdateEmpleadoAsync()
        {
            string empleadoSeleccionado = this.lstEmpleados.SelectedItem.ToString();
            string[] partes = empleadoSeleccionado.Split(" - ");
            int empno = int.Parse(partes[0]);
            string apellido = this.txtApellido.Text;
            string oficio = this.txtOficio.Text;
            int salario = int.Parse(this.txtSalario.Text);
            await this.repo.UpdateEmpleadoAsync(empno, apellido, oficio, salario);
            MessageBox.Show("Empleado actualizado correctamente.");
            this.txtApellido.Clear();
            this.txtOficio.Clear();
            this.txtSalario.Clear();
            await this.LoadEmpleadosAsync();
        }

        private async void cmbDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            await this.LoadDepartamentoAsync();
            await this.LoadEmpleadosAsync();
        }

        private async void btnInsert_Click(object sender, EventArgs e)
        {
            await this.InsertDepartamentoAsync();
        }

        private async void lstEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            await this.LoadEmpleadoIdAsync();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            await this.UpdateEmpleadoAsync();
        }
    }
}
