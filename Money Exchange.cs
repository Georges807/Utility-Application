using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
//NAME:Georges Saade
//Date:2023=07-17
//Desc: Money exchange
namespace Object_Oriented_Project_S2
{

    public partial class Money_Exchange : Form
    {
        public Money_Exchange()
        {
            InitializeComponent();
            string dir = @"C:\Test\";
            //you can use relative path .\ => where the .exe is
            //or ..\ => one folder up where the .exe is.
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
        FileStream fs = null;
        string path = @"C:\Test\MoneyConversions.txt";
        string dirPath = @"C:\Test\"; // .\Test
        string filePath = @".\Test\MoneyConversions.txt"; // .\Test\Names.txt
        string[] anumbers = new string[7];
        decimal anumber = 0;
        double value = 0;
        double value1 = 0;
        int overOption = 0;

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            Catch();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            Catch();
        }
       
        private void button1_Click(object sender, EventArgs e)
        {
            int option = 0;
            double userInput = 0;
            double result = 0;

            if (radioButton1.Checked)
            {
                option = 1;
                overOption = 1;
            }
            else if (radioButton2.Checked)
            {
                option = 2;
                overOption = 2;
            }
            else if (radioButton3.Checked)
            {
                option = 3;
                overOption = 3;
            }
            else if (radioButton4.Checked)
            {
                option = 4;
                overOption = 4;
            }
            else if (radioButton5.Checked)
            {
                option = 5;
                overOption = 5;
            }

            try
            {
                value = Convert.ToDouble(textBox1.Text);


                if (value <= 0)
                {
                    //button2.Enabled = false;
                    MessageBox.Show("Must be a positive value", "ReadMeTextFile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Catch();
                }
                else
                {
                    int i = 0;
                    switch (option)
                    {
                        case 1:
                            #region CANADA CONVERSIONS
                            try
                            {
                                //Canada
                                userInput = Convert.ToDouble(textBox1.Text);
                                textBox2.Text = userInput.ToString("0.00");
                                anumber = Convert.ToDecimal(userInput);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CAD";
                                i++;
                                //USA
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput / 133) * 100;
                                textBox5.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " USD";
                                i++;

                                //EUR
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput / 149) * 100;
                                textBox3.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " EUR";
                                i++;

                                //GBP
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput / 173) * 100;
                                textBox6.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " GBP";
                                i++;

                                //Roubles
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 68.2695);
                                textBox4.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " ROU";
                                i++;

                                //YEN
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 5.4015);
                                textBox7.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CNY";


                            }
                            catch
                            {

                                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Catch();
                            }
                            break;
                        #endregion
                        case 2:
                            #region USD CONVERSION
                            try
                            {

                                //Canada
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.3215);
                                textBox2.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CAD";
                                i++;

                                //USD
                                userInput = Convert.ToDouble(textBox1.Text);
                                textBox5.Text = userInput.ToString("0.00");
                                anumber = Convert.ToDecimal(userInput);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " USD";
                                i++;

                                //Eur
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.8904);
                                textBox3.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " EUR";
                                i++;

                                //Gbp
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.7632);
                                textBox6.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " GBP";
                                i++;

                                //Roubles
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 90.2455);
                                textBox4.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " ROU";
                                i++;

                                //Yen
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 7.1403);
                                textBox7.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CNY";
                            }
                            catch
                            {

                                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Catch();
                            }
                            break;
                        #endregion
                        case 3:
                            #region EUROS CONVERSION
                            try
                            {//CAD
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.48);
                                textBox2.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CAD";
                                i++;

                                //USA
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.12);
                                textBox5.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " USD";
                                i++;

                                //EUROS
                                userInput = Convert.ToDouble(textBox1.Text);
                                textBox3.Text = userInput.ToString("0.00");
                                anumber = Convert.ToDecimal(userInput);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " EUR";
                                i++;

                                //Gbp
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.86);
                                textBox6.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " GBP";
                                i++;

                                //Roubles
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 101.35);
                                textBox4.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " ROU";
                                i++;

                                //Ydn
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 8.02);
                                textBox7.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CNY";
                            }
                            catch
                            {

                                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Catch();
                            }
                            break;
                        #endregion
                        case 4:
                            #region GBP CONVERSION
                            try
                            {
                                //Cad
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.73);
                                textBox2.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CAD";
                                i++;

                                //USA
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.31);
                                textBox5.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " USD";
                                i++;

                                //Euros
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 1.17);
                                textBox3.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " EUR";
                                i++;


                                //Gbp
                                userInput = Convert.ToDouble(textBox1.Text);
                                textBox6.Text = userInput.ToString("0.00");
                                anumber = Convert.ToDecimal(userInput);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " GBP";
                                i++;

                                //Roubles
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 118.26);
                                textBox4.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " ROU";
                                i++;
                                //Yen
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 9.36);
                                textBox7.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CNY";
                            }
                            catch
                            {

                                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Catch();
                            }
                            break;
                        #endregion
                        case 5:
                            #region CNY CONVERSION
                            try
                            {//CAD
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.18);
                                textBox2.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CAD";
                                i++;

                                //USD
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.14);
                                textBox5.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " USD";
                                i++;

                                //Euros
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.1246);
                                textBox3.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " EUR";
                                i++;

                                //Gbp
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 0.1068);
                                textBox6.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " GBP";
                                i++;

                                //Roubles
                                userInput = Convert.ToDouble(textBox1.Text);
                                result = (userInput * 12.6354);
                                textBox4.Text = result.ToString("0.00");
                                anumber = Convert.ToDecimal(result);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " ROU";
                                i++;

                                //Yen
                                userInput = Convert.ToDouble(textBox1.Text);
                                textBox7.Text = userInput.ToString("0.00");
                                anumber = Convert.ToDecimal(userInput);
                                anumbers[i] = anumber.ToString("0.00");
                                anumbers[i] += " CNY";
                            }
                            catch
                            {

                                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                Catch();
                            }
                            break;
                            #endregion

                    }
                }
            }
            catch
            {

                MessageBox.Show("Please Enter Numerical Values", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Catch();
            }



        }
        
        private void Catch()
        {
            textBox1.Text = null;
            textBox2.Text = null;
            textBox3.Text = null;
            textBox4.Text = null;
            textBox5.Text = null;
            textBox6.Text = null;
            textBox7.Text = null;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            Catch();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
           
            try
            {
                value = Convert.ToDouble(textBox1.Text);
                value1 = Convert.ToDouble(textBox2.Text);


                if (value <= 0 || value1 <= 0 )
                {
                    //button2.Enabled = false;
                    MessageBox.Show("Not Allowed to press button till conversion is successfully done.", "ReadMeTextFile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    DateTime now = DateTime.Now;
                    string longTimeString = now.ToLongTimeString();
                    string toshortdatestring = now.ToShortDateString();
                    try
                    {
                        fs = new FileStream(path, FileMode.Append, FileAccess.Write);
                        // create the object for the input stream for a text file
                        StreamWriter textIn = new StreamWriter(fs);
                        //textIn.Write(textBox1.Text + "|");
                        //textIn.WriteLine(textBox1.Text);
                        //textIn.Write("Max, ");
                        //textIn.Write(DateTime.Now.ToString() + "\n");
                        textIn.Write(DateTime.Now.ToShortDateString() + "     " + DateTime.Now.ToLongTimeString() + "\n");
                        if (overOption != 5)
                        {
                            textIn.Write(anumbers[overOption - 1] + " = ");
                        }
                        else
                        {
                            textIn.Write(anumbers[overOption] + " = ");
                        }
                     
                        for (int i = 0; i < anumbers.Length - 1; i++)
                            {
                                textIn.Write(anumbers[i] + "; ")/* + columns[1] + "\n"*/;
                            }
                        
                       
                        textIn.WriteLine();
                        //textIn.WriteLine("Extra " + anumbers[anumbers.Length - 1]);
                        // textIn = new StreamReader(fs);
                        textIn.Close();

                    }
                    catch (FileNotFoundException)
                    {
                        MessageBox.Show(filePath + " not found.", "File Not Found");
                    }
                    catch (DirectoryNotFoundException)
                    {
                        MessageBox.Show(dirPath + " not found.", "Directory Not Found");
                    }
                    catch (IOException ex)
                    { MessageBox.Show(ex.Message, "IOException"); }
                    finally { if (fs != null) fs.Close(); }


                    //READS
                    try
                    {
                        fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read);
                        // create the object for the input stream for a text file
                        StreamReader textIn = new StreamReader(fs);
                        string textToPrint = "\t\t\tMoneyConversions \n\n";
                        // read the data from the file and store it in the list
                        while (textIn.Peek() != -1)
                        {
                            string row = textIn.ReadLine();
                            textToPrint += row + "\n";
                            //string[] columns = row.Split();
                            //textToPrint = "649, " + DateTime.Now.ToString() + ", ";
                            //for (int i = 0; i < columns.Length - 2; i++)
                            //{
                            //    textToPrint += columns[i] + ","/* + columns[1] + "\n"*/;
                            //}
                            //textToPrint += "Extra "+columns[columns.Length-1];

                        }
                        MessageBox.Show(textToPrint);
                        // close the input stream for the text file
                        textIn.Close();



                    }
                    catch (FileNotFoundException)
                    {
                        MessageBox.Show(filePath + " not found.", "File Not Found");
                    }
                    catch (DirectoryNotFoundException)
                    {
                        MessageBox.Show(dirPath + " not found.", "Directory Not Found");
                    }
                    catch (IOException ex)
                    { MessageBox.Show(ex.Message, "IOException"); }
                    finally { if (fs != null) fs.Close(); }


                }
            }
            catch
            {
                MessageBox.Show("Not Allowed to press button till conversion is successfully done.", "ReadMeTextFile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Catch();
            }
           
           
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            Catch();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            Catch();
        }
    }
}

