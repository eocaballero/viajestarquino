using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace code25I
{

    public partial class code25 : Form
    {
     
        //[DllImport("shell32.dll")]
        //static extern long shellExecute(long hwnd, String lpOperation, String lpFile, String lpParameters, String lpDirectory, long nShowCmd);

        public code25()
        {
            InitializeComponent();
            this.label1.Font = new System.Drawing.Font("Code 2 de 5 entrelacé", 90F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        }

        public void command1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void command2_Click(object sender, EventArgs e)
        {
            Clipboard.Clear();
            Clipboard.SetText(label5.Text);
        }

        public string calculCode(string chaine)
        {
            return this.calculCode(chaine, false);
        }

        public string calculCode(string chaine, bool key)
        {
            string result = "";
            int i = 0;
            int checksum = 0, dummy = 0;

            if (chaine.Length > 0)
            {
                for (i = 0; i <= chaine.Length-1; i++)
                {
                    try
                    {
                        if (System.Text.Encoding.ASCII.GetBytes(chaine.Substring(i, 1))[0] < 48 || System.Text.Encoding.ASCII.GetBytes(chaine.Substring(i, 1))[0] > 57)
                        {
                            return "";
                        }
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        return "";
                    }
                }
                if(key){
                    i = chaine.Length -1 ;
                    while(i>=0){
                        checksum = checksum + System.Int32.Parse(chaine.Substring(i,1));
                        i = i-2 ;
                    }
                    checksum = checksum*3;
                    i = chaine.Length-2 ;
                    while(i>=0){
                        checksum = checksum + System.Int32.Parse(chaine.Substring(i,1));
                        i = i-2 ;
                    }
                    System.Diagnostics.Debug.Write((10 - (checksum % 10))%10);
                    chaine = chaine + ((10 - (checksum % 10))%10) ;
                }
                /*i = 0;
                while(i<=chaine.Length-1){
                    dummy = System.Int32.Parse(chaine.Substring(i,2));
                    dummy = dummy < 94 ? dummy + 33 : dummy + 101;
                    result = result + Convert.ToChar(dummy);
                    i = i+2;
                }*/
                if (chaine.Length % 2 != 0)
                {
                    return "";
                }
                for (i = 0; i <= chaine.Length - 1; i += 2)
                {
                    dummy = System.Int32.Parse(chaine.Substring(i, 2));
                    dummy = dummy < 94 ? dummy + 33 : dummy + 101;
                    result = result + Convert.ToChar(dummy);
                    i = i + 2;
                }

                result = char.ConvertFromUtf32(201) + result + char.ConvertFromUtf32(202);

            }
            return result;
        }

        private void text1_TextChanged(object sender, EventArgs e)
        {
            string codeBarre = this.calculCode(text1.Text, cokey.Checked);
            label5.Text = codeBarre;
            label1.Text = codeBarre;
        }

        private void cokey_CheckedChanged(object sender, EventArgs e)
        {
            this.text1_TextChanged(sender, e);
        }

        private void label1_TextChanged(object sender, EventArgs e)
        {
            text1.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            text1.Focus();
        }

    }
}