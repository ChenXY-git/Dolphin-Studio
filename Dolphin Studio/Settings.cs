using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;

namespace Dolphin_Studio
{
    public partial class Settings : Form
    {
        // initial info
        public static string port_name = "COM1";
        public static Int32 baudRate = 250000;
        public static Int16 dataBits = 8;
        public static Parity com_parity = Parity.None;
        public static StopBits stopBits = StopBits.One;

        public static Settings Instance = null;
        public Main mF_Main;
        public Settings(Main mF_Main)
        {
            InitializeComponent();
            this.mF_Main = mF_Main;
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            // Initialze the Communication interface
            //COM1,115200,8bits,none,1stops
            comboBox1.Items.Clear();
            foreach (string com in System.IO.Ports.SerialPort.GetPortNames())
            {
                comboBox1.Items.Add(com);
            }
            if (comboBox1.Items.Count >= 1)
            {
                comboBox1.SelectedIndex = 0;
            }
            // baudRate
            comboBox2.SelectedIndex = 3;// 0;// baudRate
            comboBox3.SelectedIndex = 0;// data bits
            comboBox4.SelectedIndex = 0;//parity
            comboBox5.SelectedIndex = 0;//stop bits
            comboBox6.SelectedIndex = 0; //Handshake None
        }

        private void Settings_FormClosed(object sender, FormClosedEventArgs e)
        {
            Instance = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.mF_Main.serialPort1.Close();
            }
            catch
            {

            }

            try
            {
                this.mF_Main.serialPort1.PortName = comboBox1.Text.Trim();
                this.mF_Main.serialPort1.BaudRate = Convert.ToInt32(comboBox2.Text.Trim());
                this.mF_Main.serialPort1.DataBits = Convert.ToInt16(comboBox3.Text.Trim());

                if (comboBox4.SelectedIndex == 0) this.mF_Main.serialPort1.Parity = Parity.None;
                else if (comboBox4.SelectedIndex == 1) this.mF_Main.serialPort1.Parity = Parity.Odd;
                else if (comboBox4.SelectedIndex == 2) this.mF_Main.serialPort1.Parity = Parity.Even;

                else if (comboBox5.SelectedIndex == 0) this.mF_Main.serialPort1.StopBits = StopBits.One;
                else if (comboBox5.SelectedIndex == 1) this.mF_Main.serialPort1.StopBits = StopBits.Two;

                if (comboBox6.Text == "None")
                {
                    this.mF_Main.serialPort1.Handshake = Handshake.None;
                }
                else if (comboBox6.Text == "XOnXOff")
                {
                    this.mF_Main.serialPort1.Handshake = Handshake.XOnXOff;
                }
                else if (comboBox6.Text == "RequestToSend")
                {
                    this.mF_Main.serialPort1.Handshake = Handshake.RequestToSend;
                }
                else if (comboBox6.Text == "RequestToSendXOnXOff")
                {
                    this.mF_Main.serialPort1.Handshake = Handshake.RequestToSendXOnXOff;
                }

                this.mF_Main.serialPort1.Open();
                this.mF_Main.toolStripStatusLabel2.Text = comboBox1.Text + ","
                                            + comboBox2.Text + ","
                                            + comboBox3.Text + ","
                                            + comboBox4.Text + ","
                                            + comboBox5.Text + ","
                                            + comboBox6.Text;
                this.mF_Main.commIsOpen = true;

                string comPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "com.inf";
                if (File.Exists(comPath))
                {
                    System.IO.File.WriteAllText(comPath, string.Empty);
                    System.IO.File.WriteAllText(comPath, this.mF_Main.serialPort1.PortName);
                }
                else
                {
                    FileStream myFs = new FileStream(comPath, FileMode.Create);
                    StreamWriter mySw = new StreamWriter(myFs);
                    mySw.Write(this.mF_Main.serialPort1.PortName);
                    mySw.Close();
                    myFs.Close();
                }


                this.Hide();
            }
            catch
            {
                this.mF_Main.commIsOpen = false;
                MessageBox.Show("Communication Port Open Error!", "Communication Port");
                this.mF_Main.toolStripStatusLabel2.Text = "Communication Port Open Error!";
                
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            Settings_Load(sender, e);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
