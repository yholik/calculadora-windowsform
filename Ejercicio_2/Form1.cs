namespace Ejercicio_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonSuma_Click(object sender, EventArgs e)
        {

            if (isBoxVacios())
            {
                // Registro en variable lo que se ingresa por textBox
                string sNumero1 = boxIngreso1.Text;
                string sNumero2 = boxIngreso2.Text;

                // Convierto los string anteriores en int
                int numero1 = int.Parse(sNumero1);
                int numero2 = int.Parse(sNumero2);

                // Creo una variable para el resultado de la operacion y guardo el resultado
                int resultado = numero1 + numero2;



                labelResultado.Text = resultado.ToString();
                clearForm();
            }
            else {
                return;
            }                       
        }

        private void buttonResta_Click(object sender, EventArgs e)
        {

            if (isBoxVacios())
            {
                // Registro en variable lo que se ingresa por textBox
                string sNumero1 = boxIngreso1.Text;
                string sNumero2 = boxIngreso2.Text;

                // Convierto los string anteriores en int
                int numero1 = int.Parse(sNumero1);
                int numero2 = int.Parse(sNumero2);

                // Creo una variable para el resultado de la operacion y guardo el resultado
                int resultado = numero1 - numero2;

                labelResultado.Text = resultado.ToString();
                clearForm();
            }
            else {
                return;
            }
        }

        private void buttonMultiplicar_Click(object sender, EventArgs e)
        {
            if (isBoxVacios())
            {
                // Registro en variable lo que se ingresa por textBox
                string sNumero1 = boxIngreso1.Text;
                string sNumero2 = boxIngreso2.Text;

                // Convierto los string anteriores en int
                int numero1 = int.Parse(sNumero1);
                int numero2 = int.Parse(sNumero2);

                // Creo una variable para el resultado de la operacion y guardo el resultado
                int resultado = numero1 * numero2;

                labelResultado.Text = resultado.ToString();
                clearForm();

            }
            else {
                return;
            }
        }

        private void buttonDividir_Click(object sender, EventArgs e)
        {

            if (isBoxVacios())
            {
                // Registro en variable lo que se ingresa por textBox
                string sNumero1 = boxIngreso1.Text;
                string sNumero2 = boxIngreso2.Text;

                // Convierto los string anteriores en int
                int numero1 = int.Parse(sNumero1);
                int numero2 = int.Parse(sNumero2);

                // Creo una variable para el resultado de la operacion y guardo el resultado
                if (numero2 == 0)
                {
                    MessageBox.Show("No se puede dividir por 0");
                    clearForm();
                    return;
                }
                int resultado = numero1 / numero2;

                labelResultado.Text = resultado.ToString();
                clearForm();

            }
            else {
                return;
            }
        }

        private void buttonPotencia_Click(object sender, EventArgs e)
        {

            if (isBoxVacios())
            {
                // Registro en variable lo que se ingresa por textBox
                string sNumero1 = boxIngreso1.Text;
                string sNumero2 = boxIngreso2.Text;

                // Convierto los string anteriores en int
                int numero1 = int.Parse(sNumero1);
                int numero2 = int.Parse(sNumero2);

                // Creo una variable para el resultado de la operacion y guardo el resultado
                double resultado = Math.Pow(numero1, numero2);

                labelResultado.Text = resultado.ToString();
                clearForm();

            }
            else {
                return;
            }
        }

        private void clearForm() {
            boxIngreso1.Clear();
            boxIngreso2.Clear();
        }

        private bool isBoxVacios() {
           // Creo varible booleana partiendo de que no esta vacio
           bool confirmacion = true;

            // Si uno de los dos box esta vacio, entra en el if y cambiamos confirmacion a true (osea esta vacio)
            // para comprobar si esta vacio tenemos que utilizar la extension .Text
           if (string.IsNullOrEmpty(boxIngreso1.Text) || string.IsNullOrEmpty(boxIngreso2.Text)) {                
                confirmacion = false;
                MessageBox.Show("Debes ingresar numeros");
            }

           // Devolvemos el resultado 
                return confirmacion;
                      
        }
       
        
        /* private bool isTextNumerico() {
           Parto de la premisa que es verdadero que es numerico
           bool confirmacion = true;

            if(boxIngreso1.Text )

            return confirmacion;
           
        } 
    */
    
    }
}
