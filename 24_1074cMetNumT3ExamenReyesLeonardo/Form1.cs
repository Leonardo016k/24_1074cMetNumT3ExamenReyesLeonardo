using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24_1074cMetNumT3ExamenReyesLeonardo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Declaracion de variables GLOBALES**************************************
        double val1, val2, val3, val4, val5, valR1,
               val7, val8, val9, val10, val11, valR2,
               val13, val14, val15, val16, val17, valR3,
               val19, val20, val21, val22, val23, valR4,
               val25, val26, val27, val28, val29, valR5;

        double Ecu1, Ecu2, Ecu3, Ecue4, Ecue5;
        double x, y, z, s, j, Ea, Ea1, Ea2, Ea3, Ea4, Ea5;
        double xl, yl, zl, sl, jl;


        private void button2_Click(object sender, EventArgs e)
        {
            //Lemos los datos ***********************************************
            val1 = double.Parse(textBox1.Text);
            val2 = double.Parse(textBox2.Text);
            val3 = double.Parse(textBox3.Text);
            val4 = double.Parse(textBox4.Text);
            val5 = double.Parse(textBox5.Text);
            valR1 = double.Parse(textBox6.Text);
            val7 = double.Parse(textBox7.Text);
            val8 = double.Parse(textBox8.Text);
            val9 = double.Parse(textBox9.Text);
            val10 = double.Parse(textBox10.Text);
            val11 = double.Parse(textBox11.Text);
            valR2 = double.Parse(textBox12.Text);
            val13 = double.Parse(textBox13.Text);
            val14 = double.Parse(textBox14.Text);
            val15 = double.Parse(textBox15.Text);
            val16 = double.Parse(textBox16.Text);
            val17 = double.Parse(textBox17.Text);
            valR3 = double.Parse(textBox18.Text);
            val19 = double.Parse(textBox19.Text);
            val20 = double.Parse(textBox20.Text);
            val21 = double.Parse(textBox21.Text);
            val22 = double.Parse(textBox22.Text);
            val23 = double.Parse(textBox23.Text);
            valR4 = double.Parse(textBox24.Text);
            val25 = double.Parse(textBox25.Text);
            val26 = double.Parse(textBox26.Text);
            val27 = double.Parse(textBox27.Text);
            val28 = double.Parse(textBox28.Text);
            val29 = double.Parse(textBox29.Text);
            valR5 = double.Parse(textBox30.Text);
            xl = double.Parse(textBox31.Text);
            yl = double.Parse(textBox32.Text);
            zl = double.Parse(textBox33.Text);
            sl = double.Parse(textBox34.Text);
            jl = double.Parse(textBox35.Text);
            Ea = double.Parse(textBox46.Text);

            do
            {
                // calculo de variable************************************************
                x = (valR1 - val2 * yl - val3 * zl - val4 * sl - val5 * jl) / val1;
                textBox31.Text = x.ToString();
                xl = double.Parse(textBox31.Text);

                y = (valR2 - val7 * xl - val9 * zl - val10 * sl - val11 * jl) / val8;
                textBox32.Text = y.ToString();
                yl = double.Parse(textBox32.Text);

                z = (valR3 - val13 * xl - val14 * yl - val16 * sl - val17 * jl) / val15;
                textBox33.Text = z.ToString();
                zl = double.Parse(textBox33.Text);

                s = (valR4 - val19 * xl - val20 * yl - val21 * zl - val23 * jl) / val22;
                textBox34.Text = s.ToString();
                sl = double.Parse(textBox34.Text);

                j = (valR5 - val25 * xl - val26 * yl - val27 * zl - val28 * sl) / val29;
                textBox35.Text = j.ToString();
                jl = double.Parse(textBox35.Text);
                //calculo de ecuacion***************************************************
                Ecu1 = val1 * xl + val2 * yl + val3 * zl + val4 * sl + val5 * jl;
                Ecu2 = val7 * xl + val8 * yl + val9 * zl + val10 * sl + val11 * jl;
                Ecu3 = val13 * xl + val14 * yl + val15 * zl + val16 * sl + val17 * jl;
                Ecue4 = val19 * xl + val20 * yl + val21 * zl + val22 * sl + val23 * jl;
                Ecue5 = val25 * xl + val26 * yl + val27 * zl + val28 * sl + val29 * jl;
                //calculo de error*****************************************************
                Ea1 = Math.Abs((valR1 - Ecu1) / valR1) * 100;
                Ea2 = Math.Abs((valR2 - Ecu2) / valR2) * 100;
                Ea3 = Math.Abs((valR3 - Ecu3) / valR3) * 100;
                Ea4 = Math.Abs((valR4 - Ecue4) / valR4) * 100;
                Ea5 = Math.Abs((valR5 - Ecue5) / valR5) * 100;
                //Mostrar resultados**************************************************
                textBox31.Text = x.ToString();
                textBox32.Text = y.ToString();
                textBox33.Text = z.ToString();
                textBox34.Text = s.ToString();
                textBox35.Text = j.ToString();
                textBox36.Text += "\r\n" + x.ToString();
                textBox37.Text += "\r\n" + y.ToString();
                textBox38.Text += "\r\n" + z.ToString();
                textBox39.Text += "\r\n" + s.ToString();
                textBox40.Text += "\r\n" + j.ToString();
                textBox41.Text += "\r\n" + Ecu1.ToString();
                textBox42.Text += "\r\n" + Ea1.ToString();
                textBox43.Text += "\r\n" + Ecu2.ToString();
                textBox44.Text += "\r\n" + Ea2.ToString();
                textBox45.Text += "\r\n" + Ecu3.ToString();
                textBox47.Text += "\r\n" + Ea3.ToString();
                textBox48.Text += "\r\n" + Ecue4.ToString();
                textBox49.Text += "\r\n" + Ea4.ToString();
                textBox50.Text += "\r\n" + Ecue5.ToString();
                textBox51.Text += "\r\n" + Ea5.ToString();
                xl = x;
                yl = y;
                zl = z;
                sl = s;
                jl = j;

            } while (Ea1 > Ea | Ea2 > Ea | Ea3 > Ea | Ea4 > Ea | Ea5 > Ea);
    }
    private void button1_Click(object sender, EventArgs e)
        {
            //Declaracion de variables**************************************
            decimal val1, val2, val3, val4, val5, valR1,
                   val7, val8, val9, val10, val11, valR2,
                   val13, val14, val15, val16, val17, valR3,
                   val19, val20, val21, val22, val23, valR4,
                   val25, val26, val27, val28, val29, valR5;
            decimal Ecu1, Ecu2, Ecu3, Ecue4, Ecue5;
            decimal x, y, z, s, j, Ea, Ea1, Ea2, Ea3, Ea4, Ea5;
            decimal xl, yl, zl, sl, jl;

            //Lemos los datos ***********************************************
            val1 = decimal.Parse(textBox1.Text);
            val2 = decimal.Parse(textBox2.Text);
            val3 = decimal.Parse(textBox3.Text);
            val4 = decimal.Parse(textBox4.Text);
            val5 = decimal.Parse(textBox5.Text);
            valR1 = decimal.Parse(textBox6.Text);
            val7 = decimal.Parse(textBox7.Text);
            val8 = decimal.Parse(textBox8.Text);
            val9 = decimal.Parse(textBox9.Text);
            val10 = decimal.Parse(textBox10.Text);
            val11 = decimal.Parse(textBox11.Text);
            valR2 = decimal.Parse(textBox12.Text);
            val13 = decimal.Parse(textBox13.Text);
            val14 = decimal.Parse(textBox14.Text);
            val15 = decimal.Parse(textBox15.Text);
            val16 = decimal.Parse(textBox16.Text);
            val17 = decimal.Parse(textBox17.Text);
            valR3 = decimal.Parse(textBox18.Text);
            val19 = decimal.Parse(textBox19.Text);
            val20 = decimal.Parse(textBox20.Text);
            val21 = decimal.Parse(textBox21.Text);
            val22 = decimal.Parse(textBox22.Text);
            val23 = decimal.Parse(textBox23.Text);
            valR4 = decimal.Parse(textBox24.Text);
            val25 = decimal.Parse(textBox25.Text);
            val26 = decimal.Parse(textBox26.Text);
            val27 = decimal.Parse(textBox27.Text);
            val28 = decimal.Parse(textBox28.Text);
            val29 = decimal.Parse(textBox29.Text);
            valR5 = decimal.Parse(textBox30.Text);
            xl = decimal.Parse(textBox31.Text);
            yl = decimal.Parse(textBox32.Text);
            zl = decimal.Parse(textBox33.Text);
            sl = decimal.Parse(textBox34.Text);
            jl = decimal.Parse(textBox35.Text);
            Ea = decimal.Parse(textBox46.Text);

            do
            {
                // calculo de variable************************************************
                x = (valR1 - val2 * yl - val3 * zl - val4 * sl - val5 * jl) / val1;
                y = (valR2 - val7 * xl - val9 * zl - val10 * sl - val11 * jl) / val8;
                z = (valR3 - val13 * xl - val14 * yl - val16 * sl - val17 * jl) / val15;
                s = (valR4 - val19 * xl - val20 * yl - val21 * zl - val23 * jl) / val22;
                j = (valR5 - val25 * xl - val26 * yl - val27 * zl - val28 * sl) / val29;
                //calculo de ecuacion***************************************************
                Ecu1 = val1 * xl + val2 * yl + val3 * zl + val4 * sl + val5 * jl;
                Ecu2 = val7 * xl + val8 * yl + val9 * zl + val10 * sl + val11 * jl;
                Ecu3 = val13 * xl + val14 * yl + val15 * zl + val16 * sl + val17 * jl;
                Ecue4 = val19 * xl + val20 * yl + val21 * zl + val22 * sl + val23 * jl;
                Ecue5 = val25 * xl + val26 * yl + val27 * zl + val28 * sl + val29 * jl;
                //calculo de error*****************************************************
                Ea1 = Math.Abs((valR1 - Ecu1) / valR1) * 100;
                Ea2 = Math.Abs((valR2 - Ecu2) / valR2) * 100;
                Ea3 = Math.Abs((valR3 - Ecu3) / valR3) * 100;
                Ea4 = Math.Abs((valR4 - Ecue4) / valR4) * 100;
                Ea5 = Math.Abs((valR5 - Ecue5) / valR5) * 100;
                //Mostrar resultados**************************************************
                textBox31.Text = x.ToString();
                textBox32.Text = y.ToString();
                textBox33.Text = z.ToString();
                textBox34.Text = s.ToString();
                textBox35.Text = j.ToString();
                textBox36.Text += "\r\n" + x.ToString();
                textBox37.Text += "\r\n" + y.ToString();
                textBox38.Text += "\r\n" + z.ToString();
                textBox39.Text += "\r\n" + s.ToString();
                textBox40.Text += "\r\n" + j.ToString();
                textBox41.Text += "\r\n" + Ecu1.ToString();
                textBox42.Text += "\r\n" + Ea1.ToString();
                textBox43.Text += "\r\n" + Ecu2.ToString();
                textBox44.Text += "\r\n" + Ea2.ToString();
                textBox45.Text += "\r\n" + Ecu3.ToString();
                textBox47.Text += "\r\n" + Ea3.ToString();
                textBox48.Text += "\r\n" + Ecue4.ToString();
                textBox49.Text += "\r\n" + Ea4.ToString();
                textBox50.Text += "\r\n" + Ecue5.ToString();
                textBox51.Text += "\r\n" + Ea5.ToString();
                xl = x;
                yl = y;
                zl = z;
                sl = s;
                jl = j;

            } while (Ea1 > Ea | Ea2 > Ea | Ea3 > Ea | Ea4 > Ea | Ea5 > Ea);
        }
    }
}
