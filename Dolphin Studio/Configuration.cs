using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using static Dolphin_Studio.Main;

namespace Dolphin_Studio
{
    public partial class Configuration : Form
    {
        public static Configuration Instance = null;
        public Main mF_Main;
        public Configuration(Main mF_Main)
        {
            InitializeComponent();
            this.mF_Main = mF_Main;
        }

        public struct PosThres_Config_t
        {
            public UInt16 position;
            public UInt16 threshold;
        }

        PosThres_Config_t[] posThresCfg = new PosThres_Config_t[10]; 
        private void Configuration_Load(object sender, EventArgs e)
        {

        }

        private void Configuration_FormClosed(object sender, FormClosedEventArgs e)
        {
            Instance = null;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void handReadFlashContent(byte[] buff, Int32 length)
        {
            UInt32 freq_Hz;
            UInt16 sendPulsesNum;
            UInt16 soundSpeed;
            UInt32 STC_GAIN_0;
            UInt16 STC_GAIN_1;
            UInt16 STC_GAIN_2;
            UInt16 STC_GAIN_3;
            UInt16 STC_GAIN_4;
            UInt16 pec = 0;
            for (Int32 i = 0; i < length; i++)
            {
                if (buff[i] == 0x55 && buff[i + 1] == 0xA3 && buff[i + 2] == 0x3C && buff[i + 3] == 0x00)
                {
                    for (UInt16 j = (UInt16)(i+4); j < (UInt16)(i+64); j++)
                    {
                        pec += buff[j];
                    }
                    pec = (byte)pec;
                    if (buff[i+64] == pec) {

                        freq_Hz             = (UInt32)buff[i + 4] + ((UInt32)buff[i + 5] << 8) + ((UInt32)buff[i + 6] << 16) + ((UInt32)buff[i + 7] << 24);
                        sendPulsesNum       = (UInt16)((UInt32)buff[i + 8] + ((UInt32)buff[i + 9] << 8));
                        soundSpeed          = (UInt16)((UInt32)buff[i + 10] + ((UInt32)buff[i + 11] << 8));
                        STC_GAIN_0          = (UInt32)buff[i + 12] + ((UInt32)buff[i + 13] << 8) + ((UInt32)buff[i + 14] << 16) + ((UInt32)buff[i + 15] << 24);
                        STC_GAIN_1          = (UInt16)((UInt32)buff[i + 16] + ((UInt32)buff[i + 17] << 8));
                        STC_GAIN_2          = (UInt16)((UInt32)buff[i + 18] + ((UInt32)buff[i + 19] << 8));
                        STC_GAIN_3          = (UInt16)((UInt32)buff[i + 20] + ((UInt32)buff[i + 21] << 8));
                        STC_GAIN_4          = (UInt16)((UInt32)buff[i + 22] + ((UInt32)buff[i + 23] << 8));

                        comboBox21.Text = freq_Hz.ToString();
                        comboBox25.Text = sendPulsesNum.ToString();
                        comboBox26.Text = soundSpeed.ToString();

                        comboBox24.Text = STC_GAIN_0.ToString();
                        comboBox23.Text = STC_GAIN_1.ToString();
                        comboBox22.Text = STC_GAIN_2.ToString();
                        comboBox27.Text = STC_GAIN_3.ToString();
                        comboBox28.Text = STC_GAIN_4.ToString();

                        posThresCfg[0].position  = (UInt16)((UInt32)buff[i + 24] + ((UInt32)buff[i + 25] << 8)); comboBox1.Text = posThresCfg[0].position.ToString();
                        posThresCfg[0].threshold = (UInt16)((UInt32)buff[i + 26] + ((UInt32)buff[i + 27] << 8)); comboBox2.Text = posThresCfg[0].threshold.ToString();

                        posThresCfg[1].position  = (UInt16)((UInt32)buff[i + 28] + ((UInt32)buff[i + 29] << 8)); comboBox3.Text = posThresCfg[1].position.ToString();
                        posThresCfg[1].threshold = (UInt16)((UInt32)buff[i + 30] + ((UInt32)buff[i + 31] << 8)); comboBox4.Text = posThresCfg[1].threshold.ToString();

                        posThresCfg[2].position  = (UInt16)((UInt32)buff[i + 32] + ((UInt32)buff[i + 33] << 8)); comboBox5.Text = posThresCfg[2].position.ToString();
                        posThresCfg[2].threshold = (UInt16)((UInt32)buff[i + 34] + ((UInt32)buff[i + 35] << 8)); comboBox6.Text = posThresCfg[2].threshold.ToString();

                        posThresCfg[3].position  = (UInt16)((UInt32)buff[i + 36] + ((UInt32)buff[i + 37] << 8)); comboBox7.Text = posThresCfg[3].position.ToString();
                        posThresCfg[3].threshold = (UInt16)((UInt32)buff[i + 38] + ((UInt32)buff[i + 39] << 8)); comboBox8.Text = posThresCfg[3].threshold.ToString();

                        posThresCfg[4].position  = (UInt16)((UInt32)buff[i + 40] + ((UInt32)buff[i + 41] << 8)); comboBox9.Text = posThresCfg[4].position.ToString();
                        posThresCfg[4].threshold = (UInt16)((UInt32)buff[i + 42] + ((UInt32)buff[i + 43] << 8)); comboBox10.Text = posThresCfg[4].threshold.ToString();

                        posThresCfg[5].position  = (UInt16)((UInt32)buff[i + 44] + ((UInt32)buff[i + 45] << 8)); comboBox11.Text = posThresCfg[5].position.ToString();
                        posThresCfg[5].threshold = (UInt16)((UInt32)buff[i + 46] + ((UInt32)buff[i + 47] << 8)); comboBox12.Text = posThresCfg[5].threshold.ToString();

                        posThresCfg[6].position  = (UInt16)((UInt32)buff[i + 48] + ((UInt32)buff[i + 49] << 8)); comboBox13.Text = posThresCfg[6].position.ToString();
                        posThresCfg[6].threshold = (UInt16)((UInt32)buff[i + 50] + ((UInt32)buff[i + 51] << 8)); comboBox14.Text = posThresCfg[6].threshold.ToString();

                        posThresCfg[7].position  = (UInt16)((UInt32)buff[i + 52] + ((UInt32)buff[i + 53] << 8)); comboBox15.Text = posThresCfg[7].position.ToString();
                        posThresCfg[7].threshold = (UInt16)((UInt32)buff[i + 54] + ((UInt32)buff[i + 55] << 8)); comboBox16.Text = posThresCfg[7].threshold.ToString();

                        posThresCfg[8].position  = (UInt16)((UInt32)buff[i + 56] + ((UInt32)buff[i + 57] << 8)); comboBox17.Text = posThresCfg[8].position.ToString();
                        posThresCfg[8].threshold = (UInt16)((UInt32)buff[i + 58] + ((UInt32)buff[i + 59] << 8)); comboBox18.Text = posThresCfg[8].threshold.ToString();

                        posThresCfg[9].position  = (UInt16)((UInt32)buff[i + 60] + ((UInt32)buff[i + 61] << 8)); comboBox19.Text = posThresCfg[9].position.ToString();
                        posThresCfg[9].threshold = (UInt16)((UInt32)buff[i + 62] + ((UInt32)buff[i + 63] << 8)); comboBox20.Text = posThresCfg[9].threshold.ToString();


                        for (int k = 0; k < 10; k++)
                        {
                            mF_Main.echoPosThresCfg[k].position = posThresCfg[k].position;
                            mF_Main.echoPosThresCfg[k].threshold = posThresCfg[k].threshold;
                        }
                        mF_Main.rtSoundSpeed = soundSpeed;
                        mF_Main.updateEchoThresholdInfo();

                        toolStripStatusLabel1.Text = "Get Response";
                    }
                }
            }
        }

        public void button3_Click(object sender, EventArgs e)
        {
            byte[] serialbuff = new byte[32768];
            UInt16 length = 60;
            byte[] payload = new byte[5];
            payload[0] = CMD_HEAD;
            payload[1] = ECHO_CMD.READ_FLASH;
            payload[2] = (byte)(length >> 0);
            payload[3] = (byte)(length >> 8);
            payload[4] = 0;
            mF_Main.ReadFlash = 1;

            try
            {
                
                mF_Main.serialPort1.DiscardInBuffer();
                mF_Main.serialPort1.Write(payload, 0, payload.Length);
                toolStripStatusLabel1.Text = "Sent Read Command";
                Thread.Sleep(100);

                Int32 comRcvCount = mF_Main.serialPort1.BytesToRead;
                mF_Main.serialPort1.Read(serialbuff, 0, comRcvCount);
                if (comRcvCount >= 65) { 
                    handReadFlashContent(serialbuff, comRcvCount);
                }

            }
            catch
            {
                MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UInt32 freq_Hz;
            UInt16 sendPulsesNum;
            UInt16 soundSpeed;

            UInt16 STC_GAIN_0;
            UInt16 STC_GAIN_1;
            UInt16 STC_GAIN_2;
            UInt16 STC_GAIN_3;
            UInt16 STC_GAIN_4;
            UInt16 STC_GAIN_5;
            UInt16 STC_GAIN_6;
            UInt16 STC_GAIN_7;
            UInt16 STC_GAIN_8;
            UInt16 STC_GAIN_9;

            try
            {
                freq_Hz             = Convert.ToUInt32(comboBox21.Text);
                sendPulsesNum       = Convert.ToUInt16(comboBox25.Text);
                soundSpeed          = Convert.ToUInt16(comboBox26.Text);
                STC_GAIN_0          = Convert.ToUInt16(comboBox24.Text);
                STC_GAIN_1          = Convert.ToUInt16(comboBox23.Text);
                STC_GAIN_2           = Convert.ToUInt16(comboBox22.Text);
                STC_GAIN_3           = Convert.ToUInt16(comboBox27.Text);
                STC_GAIN_4           = Convert.ToUInt16(comboBox28.Text);
                STC_GAIN_5 = Convert.ToUInt16(comboBox31.Text);
                STC_GAIN_6 = Convert.ToUInt16(comboBox32.Text);
                STC_GAIN_7 = Convert.ToUInt16(comboBox33.Text);
                STC_GAIN_8 = Convert.ToUInt16(comboBox29.Text);
                STC_GAIN_9 = Convert.ToUInt16(comboBox30.Text);

                posThresCfg[0].position = Convert.ToUInt16(comboBox1.Text);  posThresCfg[0].threshold = Convert.ToUInt16(comboBox2.Text);
                posThresCfg[1].position = Convert.ToUInt16(comboBox3.Text);  posThresCfg[1].threshold = Convert.ToUInt16(comboBox4.Text);
                posThresCfg[2].position = Convert.ToUInt16(comboBox5.Text);  posThresCfg[2].threshold = Convert.ToUInt16(comboBox6.Text);
                posThresCfg[3].position = Convert.ToUInt16(comboBox7.Text);  posThresCfg[3].threshold = Convert.ToUInt16(comboBox8.Text);
                posThresCfg[4].position = Convert.ToUInt16(comboBox9.Text);  posThresCfg[4].threshold = Convert.ToUInt16(comboBox10.Text);
                posThresCfg[5].position = Convert.ToUInt16(comboBox11.Text); posThresCfg[5].threshold = Convert.ToUInt16(comboBox12.Text);
                posThresCfg[6].position = Convert.ToUInt16(comboBox13.Text); posThresCfg[6].threshold = Convert.ToUInt16(comboBox14.Text);
                posThresCfg[7].position = Convert.ToUInt16(comboBox15.Text); posThresCfg[7].threshold = Convert.ToUInt16(comboBox16.Text);
                posThresCfg[8].position = Convert.ToUInt16(comboBox17.Text); posThresCfg[8].threshold = Convert.ToUInt16(comboBox18.Text);
                posThresCfg[9].position = Convert.ToUInt16(comboBox19.Text); posThresCfg[9].threshold = Convert.ToUInt16(comboBox20.Text);

                for (int k = 0; k < 10; k++)
                {
                    mF_Main.echoPosThresCfg[k].position = posThresCfg[k].position;
                    mF_Main.echoPosThresCfg[k].threshold = posThresCfg[k].threshold;
                }
                mF_Main.rtSoundSpeed = soundSpeed;
                mF_Main.updateEchoThresholdInfo();

            }
            catch
            {
                return;
            }


            UInt16 length = 60;
            byte[] payload = new byte[65];
            payload[0] = CMD_HEAD;
            payload[1] = ECHO_CMD.SET_PARAM_TO_RAM;
            payload[2] = (byte)(length >> 0);
            payload[3] = (byte)(length >> 8);

            payload[4] = (byte)(freq_Hz >> 0);
            payload[5] = (byte)(freq_Hz >> 8);
            payload[6] = (byte)(freq_Hz >> 16);
            payload[7] = (byte)(freq_Hz >> 24);

            payload[8] = (byte)(sendPulsesNum >> 0);
            payload[9] = (byte)(sendPulsesNum >> 8);

            payload[10] = (byte)(soundSpeed >> 0);
            payload[11] = (byte)(soundSpeed >> 8);


            payload[12] = (byte)(STC_GAIN_0 >> 0);
            payload[13] = (byte)(STC_GAIN_0 >> 8);
            payload[14] = (byte)(STC_GAIN_0 >> 16);
            payload[15] = (byte)(STC_GAIN_0 >> 24);

            payload[16] = (byte)(STC_GAIN_1 >> 0);
            payload[17] = (byte)(STC_GAIN_1 >> 8);

            payload[18] = (byte)(STC_GAIN_2 >> 0);
            payload[19] = (byte)(STC_GAIN_2 >> 8);

            payload[20] = (byte)(STC_GAIN_3 >> 0);
            payload[21] = (byte)(STC_GAIN_3 >> 8);

            payload[22] = (byte)(STC_GAIN_4 >> 0);
            payload[23] = (byte)(STC_GAIN_4 >> 8);


            for (UInt16 i = 0; i < 10; i++)
            {
                payload[24 + i * 4] = (byte)(posThresCfg[i].position >> 0);
                payload[25 + i * 4] = (byte)(posThresCfg[i].position >> 8);
                payload[26 + i * 4] = (byte)(posThresCfg[i].threshold >> 0);
                payload[27 + i * 4] = (byte)(posThresCfg[i].threshold >> 8);
            }
            UInt16 pec = 0;
            for (UInt16 i = 0; i < length; i++)
            {
                pec += payload[4 + i];
            }
            payload[64] =(byte)pec;

            try
            {
                mF_Main.serialPort1.DiscardInBuffer();
                mF_Main.serialPort1.Write(payload, 0, payload.Length);
                toolStripStatusLabel1.Text = "Sent Write Command";
                Thread.Sleep(100);

            }
            catch
            {
                MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UInt16 length = 60;
            byte[] payload = new byte[5];
            payload[0] = CMD_HEAD;
            payload[1] = ECHO_CMD.WRITE_FLASH;
            payload[2] = (byte)(length >> 0);
            payload[3] = (byte)(length >> 8);
            payload[4] = 0;

            try
            {
                mF_Main.serialPort1.DiscardInBuffer();
                mF_Main.serialPort1.Write(payload, 0, payload.Length);
                toolStripStatusLabel1.Text = "Sent Save To Flash Command";
                Thread.Sleep(200);
            }
            catch
            {
                MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void comboBox24_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
