namespace pryVillagraSP3
{
    public partial class Repuestos : Form
    {
        public Repuestos()
        {
            InitializeComponent();
            cmbMarca.Items.Add("Peugeot (P)");
            cmbMarca.Items.Add("Renault (R)");
            cmbMarca.Items.Add("Fiat (F)");

        }
        public static string[] vecDatos = new string[100];
        string marca;
        string origen;
        int numero;
        string descripcion;
        decimal precio;
        int indice = 0;

        string[,] matRespuesto = new string[100, 5];

        int indiceGrabar = 0;

        private void nudPrecio_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string[,] matRespuesto = new string[4, 5];

            int indiceGrabar = 0;

            matRespuesto[indiceGrabar, 0] = "marca";
            matRespuesto[indiceGrabar, 1] = "origen";
            matRespuesto[indiceGrabar, 2] = "numero";
            matRespuesto[indiceGrabar, 3] = "precio";
            matRespuesto[indiceGrabar, 4] = "descripcion";

            indiceGrabar++;

        }


        private void AppRepuestos_Load(object sender, EventArgs e)
        {
            
            MessageBox.Show("Datos Cargados");

            List<string> origenes = new List<string>();
            List<string> listaMarcas = new List<string>();

            for (int filas = 0; filas < matRespuesto.GetLength(0); filas++)
            {
                dgvDatos.Rows.Add(matRespuesto[filas, 0],
                matRespuesto[filas, 1],
                matRespuesto[filas, 2],
                matRespuesto[filas, 3],
                matRespuesto[filas, 4]);
                if (!listaMarcas.Contains(matRespuesto[filas, 0]))
                {
                    listaMarcas.Add(matRespuesto[filas, 0]);
                }


                if (!origenes.Contains(matRespuesto[filas, 1]))
                {
                    origenes.Add(matRespuesto[filas, 1]);
                }

            }

            cboMarcaFiltro.DataSource = listaMarcas;
            cmbOrigenFiltro.DataSource = origenes;

        }

        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void mtbNumero_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mtbNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back) ;
            e.Handled = true;

        }

        private void gboDatos_Enter(object sender, EventArgs e)
        {

        }

        
        


    }


}
