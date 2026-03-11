using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Dolphin_Studio.Properties;
using Dolphin_Studio;
using System.Threading;
using System.Diagnostics;
using System.Reflection;
using System.Xml.Linq;
using static Dolphin_Studio.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms.DataVisualization.Charting;

namespace Dolphin_Studio
{
    public partial class Main : Form
    {
        volatile public bool commIsOpen = false;
        Settings f_ComSetting;
        About f_about;

        Configuration f_Configuration = null;

        public struct EchoConfig_t{ 
            public UInt32 freq_Hz;
            public UInt32 STC_GAIN_0;
            public UInt32 afterShockTime;
            public UInt32 distanceComp;
            public UInt32 sendPulsesNum;
            public UInt32 soundSpeed;
            public UInt32 sendInterval;
            public UInt32 receivedThreshold;
        }


        
        public const UInt16 TOTAL_DATA_LEN = 714;
        public const UInt16 EXT_DATA_LEN = 14;
        public const UInt16 ECHO_DATA_LEN = 700;
        public const UInt16 ECHO_DATA_INTERVAL = 25;//(us)
        public byte[] echo_threshold = new byte[ECHO_DATA_LEN];
        public byte[] echo_data = new byte[ECHO_DATA_LEN];

        public UInt16 battVolt = 0;
        public Int16 ptat = 0;
        public UInt16 blindTime = 0;
        public UInt16 blindZone = 0;
        public UInt16 EchoHigh = 0;
        public UInt16 EchoWidth = 0;
        public UInt16 distance = 0;
        public UInt16 EchoPos = 0;
        public UInt16 ReadFlash = 0;


        public EchoConfig_t echoConfig_T;
        public UInt32 rtSoundSpeed = 343;
        public PosThres_Config_t[] echoPosThresCfg = new PosThres_Config_t[10];

        UInt16 lastBattVolt = 0;
        Int16 lastPtat = 0;
        UInt16 lastBlindTime = 0;
        UInt16 lastEchoHigh = 0;
        UInt16 lastEchoWidth = 0;
        UInt16 lastDistance = 0;
        UInt16 lastEchoPos = 0;

        public Main()
        {
            InitializeComponent();
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        public const byte CMD_HEAD = 0x55;
        public struct ECHO_CMD
        {
            public const Byte SET_PARAM_TO_RAM  = 0x20;
            public const Byte START_TEST        = 0x21;
            public const Byte WRITE_FLASH       = 0x22;
            public const Byte READ_FLASH        = 0x23;
            public const Byte READ_PARAM        = 0x24;
            public const Byte GET_TEST_DATA     = 0xA1;
            public const Byte GET_FLASH_DATA    = 0xA3;
            public const Byte GET_PARAM         = 0xA4;
        }


        public void updateEchoThresholdInfo()
        {
            UInt16 indexStart = 0;
            UInt16 indexEnd = (UInt16)(echoPosThresCfg[0].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[0].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[1].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[1].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[2].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[2].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[3].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[3].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[4].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[4].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[5].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[5].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[6].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[6].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[7].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[7].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[8].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[8].threshold;
            }

            indexStart = indexEnd;
            indexEnd = (UInt16)(echoPosThresCfg[9].position / ECHO_DATA_INTERVAL);
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[9].threshold;
            }

            indexStart = indexEnd;
            indexEnd = ECHO_DATA_LEN;
            for (UInt16 i = indexStart; i < indexEnd; i++)
            {
                echo_threshold[i] = (byte)echoPosThresCfg[9].threshold;
            }



        }

        private void main_Load(object sender, EventArgs e)
        {
            string comPath = System.AppDomain.CurrentDomain.SetupInformation.ApplicationBase + "com.inf";
            string strLine = null;
            if (File.Exists(comPath))
            {
                FileStream fs = new FileStream(comPath, FileMode.Open, FileAccess.Read);
                StreamReader m_StreamReader = new StreamReader(fs);
                m_StreamReader.BaseStream.Seek(0, SeekOrigin.Begin);
                strLine = m_StreamReader.ReadLine();
                m_StreamReader.Close();
                fs.Close();
            }
            else
            {
                FileStream myFs = new FileStream(comPath, FileMode.Create);
                StreamWriter mySw = new StreamWriter(myFs);
                mySw.Write("");
                mySw.Close();
                myFs.Close();
            }

            try
            {
                if (strLine != null) serialPort1.PortName = strLine;
                else serialPort1.PortName = "COM1";
                serialPort1.BaudRate = 250000;
                serialPort1.DataBits = 8;
                serialPort1.Parity = Parity.None;
                serialPort1.StopBits = StopBits.One;
                serialPort1.Handshake = Handshake.None;
                serialPort1.Open();
                toolStripStatusLabel2.Text = serialPort1.PortName + ","
                                            + serialPort1.BaudRate.ToString() + ","
                                            + serialPort1.DataBits.ToString() + ","
                                            + "none" + ","
                                            + "1" + ",none";
                commIsOpen = true;
            }
            catch
            {
                MessageBox.Show("Communication Port Open Error!", "Communication Port", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                toolStripStatusLabel2.Text = "Communication Port Open Error!";
                commIsOpen = false;
                if (Settings.Instance == null)
                {
                    f_ComSetting = new Settings(this);
                    Settings.Instance = f_ComSetting;
                }
                f_ComSetting.Show();
            }
            echoPosThresCfg[0].position = 3500; echoPosThresCfg[0].threshold = 220;
            echoPosThresCfg[1].position = 5000; echoPosThresCfg[1].threshold = 200;
            echoPosThresCfg[2].position = 6000; echoPosThresCfg[2].threshold = 185;
            echoPosThresCfg[3].position = 7000; echoPosThresCfg[3].threshold = 173;
            echoPosThresCfg[4].position = 8200; echoPosThresCfg[4].threshold = 160;
            echoPosThresCfg[5].position = 9400; echoPosThresCfg[5].threshold = 155;
            echoPosThresCfg[6].position = 10600; echoPosThresCfg[6].threshold = 150;
            echoPosThresCfg[7].position = 12000; echoPosThresCfg[7].threshold = 145;
            echoPosThresCfg[8].position = 13000; echoPosThresCfg[8].threshold = 142;
            echoPosThresCfg[9].position = 14000; echoPosThresCfg[9].threshold = 140;

            updateEchoThresholdInfo();

            comboBox1.SelectedIndex = 2;

            chart1.ChartAreas[0].AxisX.CustomLabels.Clear();
            chart1.ChartAreas[0].AxisX.Title = "Time[ us ]";
            for (int i = 0; i < 601; i++)
            {
                if ((i % 100) == 0)
                {
                    CustomLabel label = new CustomLabel();
                    label.Text = (i * 25).ToString();
                    label.FromPosition = i - 50;
                    label.ToPosition = i + 50;
                    //label.GridTicks = GridTickTypes.Gridline;
                    chart1.ChartAreas[0].AxisX.CustomLabels.Add(label);
                }
            }
            displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance,EchoPos);

            if (Configuration.Instance == null)
            {
                f_Configuration = new Configuration(this);
                Configuration.Instance = f_Configuration;
            }
            f_Configuration.Show();

        }

        private void uSBCOMSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Settings.Instance == null)
            {
                f_ComSetting = new Settings(this);
                Settings.Instance = f_ComSetting;
            }
            f_ComSetting.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (About.Instance == null)
            {
                f_about = new About(this);
                About.Instance = f_about;
            }
            f_about.Show();
        }

        int autoSend_interval = 5;
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            autoSend_interval = Convert.ToInt32(comboBox1.Text);
            if (checkBox1.Checked == true)
            {
                try
                {
                    f_Configuration.button1.Enabled = false;
                    f_Configuration.button2.Enabled = false;
                    f_Configuration.button3.Enabled = false;
                }
                catch
                {

                }

                timer1.Interval = autoSend_interval;
                timer1.Enabled = true;
            }
            else
            {
                try
                {
                    f_Configuration.button1.Enabled = true;
                    f_Configuration.button2.Enabled = true;
                    f_Configuration.button3.Enabled = true;
                }
                catch
                {

                }
                timer1.Enabled = false;
            }
        }

        public void Soft_Sleep(int us)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            while (stopWatch.ElapsedTicks * 1000000 / Stopwatch.Frequency < us)
            {
            }
            stopWatch.Stop();
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    button1.Enabled = false;
        //    UInt16 length = 1500;
        //    byte[] payload = new byte[5] ;
        //    payload[0] = CMD_HEAD;
        //    payload[1] = ECHO_CMD.START_TEST;
        //    payload[2] = (byte)(length >> 0);
        //    payload[3] = (byte)(length >> 8);
        //    payload[4] = 0;

        //    try
        //    {
        //        serialPort1.DiscardInBuffer();
        //        if (checkBox2.Checked == true)
        //        {
        //            serialPort1.Write(payload, 0, payload.Length);
        //        }
        //        else
        //        {
        //            serialPort1.Write(payload, 0, payload.Length - 1);
        //        }
        //        Thread.Sleep(500);

        //        byte[] serialbuff = new byte[32768];
        //        Int32 comRcvCount = serialPort1.BytesToRead;
        //        serialPort1.Read(serialbuff, 0, comRcvCount);
                
        //        if (comRcvCount >= (1500 + 5))
        //        {
        //            Int32 offset = handleEchoData(serialbuff, comRcvCount);
        //            if (offset != int.MaxValue)
        //            {
        //                battVolt  = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 0] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 1] << 8));
        //                ptat      = (Int16)(((UInt32)serialbuff[offset  + 4 + ECHO_DATA_LEN + 2] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 3] << 8));
        //                blindTime = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 4] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 5] << 8));
        //                EchoHigh = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 6] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 7] << 8));
        //                EchoWidth = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 8] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 9] << 8));
        //                distance  = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 10] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 11] << 8));
        //                EchoPos = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 12] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 13] << 8));

        //                for (UInt16 i = 0; i < ECHO_DATA_LEN; i++)
        //                {
        //                    echo_data[i] = serialbuff[offset + 4 + i];
        //                }

        //                displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance,EchoPos);
        //            }
        //        }
        //        /*
        //        Random random = new Random();
        //        for (UInt16 i = 0; i < ECHO_DATA_LEN; i++)
        //        {
        //            echo_data[i] = (byte)(i%100);// (byte)random.Next(0,255);
        //        }

        //        displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance);
        //        */
        //    }
        //    catch
        //    {
        //        MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //    button1.Enabled = true;
        //}

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            // 用宏定义替代硬编码，避免出错
            UInt16 length = TOTAL_DATA_LEN;//上位机下发需要下位机回传的数据长度
            byte[] payload = new byte[5];
            payload[0] = CMD_HEAD;
            payload[1] = ECHO_CMD.START_TEST;
            payload[2] = (byte)(length >> 0);
            payload[3] = (byte)(length >> 8);
            payload[4] = 0;

            try
            {
                serialPort1.DiscardInBuffer();
                if (checkBox2.Checked == true)
                {
                    serialPort1.Write(payload, 0, payload.Length);
                }
                else
                {
                    serialPort1.Write(payload, 0, payload.Length - 1);
                }
                Thread.Sleep(500);

                byte[] serialbuff = new byte[32768];
                Int32 comRcvCount = serialPort1.BytesToRead;
                serialPort1.Read(serialbuff, 0, comRcvCount);

              
                if (comRcvCount >= (TOTAL_DATA_LEN + 5))
                {
                    Int32 offset = handleEchoData(serialbuff, comRcvCount);
                    if (offset != int.MaxValue)
                    {
                        // 核心修正：按下位机的存储位置解析（TOTAL_DATA_LEN = 下位机ENVELOPE_CNT）
                        // 下位机存储位置 → 上位机解析偏移（offset+4是命令头偏移，+数据起始位）
                        // 1. blindTime：下位机存在 ENVELOPE_CNT-8、ENVELOPE_CNT-7
                        blindTime = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 8)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 7)] << 8));
                        // 2. EchoHigh：下位机存在 ENVELOPE_CNT-6、ENVELOPE_CNT-5
                        EchoHigh = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 6)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 5)] << 8));
                        // 3. EchoWidth：下位机存在 ENVELOPE_CNT-4、ENVELOPE_CNT-3
                        EchoWidth = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 4)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 3)] << 8));
                        // 4. distance：下位机存在 ENVELOPE_CNT-2、ENVELOPE_CNT-1
                        distance = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 2)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 1)] << 8));
                        // 5. EchoPos：下位机存在 ENVELOPE_CNT-14、ENVELOPE_CNT-13
                        EchoPos = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 14)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 13)] << 8));
                       
                        battVolt = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 12)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 11)] << 8));
                        ptat = (Int16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 10)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 9)] << 8));

                        // 波形数据解析（0 ~ ECHO_DATA_LEN-1 → 正确）
                        for (UInt16 i = 0; i < ECHO_DATA_LEN; i++)
                        {
                            echo_data[i] = serialbuff[offset + 4 + i];
                        }

                        displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance, EchoPos);
                    }
                }
            }
            catch
            {
                MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            button1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (Configuration.Instance == null)
            {
                f_Configuration = new Configuration(this);
                Configuration.Instance = f_Configuration;
            }
            f_Configuration.Show();
        }

        private void displayCurve(byte[] rtData, byte[] rtThreshold, UInt16 length, UInt16 battVolt, Int16 ptat, UInt16 blindTime, UInt16 EchoHigh, UInt16 EchoWidth, UInt16 distance, UInt16 EchoPos)
        {
            List<int> x_d = new List<int>();
            List<int> y_d = new List<int>();
            List<int> x_t = new List<int>();
            List<int> y_t = new List<int>();

            this.chart1.Series[0].Points.Clear();
            this.chart1.Series[1].Points.Clear();

            for (UInt16 i = 0; i < length; i++){
                x_d.Add(i);
                y_d.Add(rtData[i]);
            }
            //for (UInt16 i = length; i < 1501; i++)
            //{
            //    x_d.Add(i);
            //    y_d.Add(rtData[length - 1]);
            //}

            for (UInt16 i = 0; i < length; i++){
                x_t.Add(i);
                y_t.Add(rtThreshold[i]);
            }

            //for (UInt16 i = length; i < 1501; i++)
            //{
            //    x_t.Add(i);
            //    y_t.Add(rtThreshold[length - 1]);
            //}

            this.chart1.Series[0].Points.DataBindXY(x_d, y_d);
            this.chart1.Series[1].Points.DataBindXY(x_t, y_t);

            if (lastBattVolt != battVolt)
            {
                comboBox2.ForeColor = Color.Blue;
                lastBattVolt = battVolt;
            }
            else
            {
                comboBox2.ForeColor = Color.Black;
            }

            if (lastPtat != ptat)
            {
                comboBox3.ForeColor = Color.Blue;
                lastPtat = ptat;
            }
            else
            {
                comboBox3.ForeColor = Color.Black;
            }

            if (lastBlindTime != blindTime)
            {
                comboBox4.ForeColor = Color.Blue;
                comboBox8.ForeColor = Color.Blue;
                lastBlindTime = blindTime;
            }
            else
            {
                comboBox4.ForeColor = Color.Black;
                comboBox8.ForeColor = Color.Black;
            }

            if (lastEchoHigh != EchoHigh)
            {
                comboBox5.ForeColor = Color.Blue;
                lastEchoHigh = EchoHigh;
            }
            else
            {
                comboBox5.ForeColor = Color.Black;
            }

            if (lastEchoWidth != EchoWidth)
            {
                comboBox6.ForeColor = Color.Blue;
                lastEchoWidth = EchoWidth;
            }
            else
            {
                comboBox6.ForeColor = Color.Black;
            }

            if (lastDistance != distance)
            {
                comboBox7.ForeColor = Color.Blue;
                lastDistance = distance;
            }
            else
            {
                comboBox7.ForeColor = Color.Black;
            }

            if (lastEchoPos != EchoPos)
            {
                comboBox9.ForeColor = Color.Blue;
                lastEchoPos = EchoPos;
            }
            else
            {
                comboBox9.ForeColor = Color.Black;
            }
            comboBox2.Text = battVolt.ToString();
            comboBox3.Text = ptat.ToString();
            comboBox4.Text = blindTime.ToString();
            comboBox5.Text = EchoHigh.ToString();
            comboBox6.Text = EchoWidth.ToString();
            comboBox7.Text = distance.ToString();
            comboBox9.Text = EchoPos.ToString();
            blindZone = (UInt16)(blindTime * rtSoundSpeed * 100 /(2* 1000000)-1);
            comboBox8.Text = blindZone.ToString();

        }
        
        private Int32 handleEchoData(byte[] buff, int length)
        {
            Int32 offset = int.MaxValue;
            UInt32 pec = 0;
            // 协议头长度4字节，数据长度至少需要 4 + TOTAL_DATA_LEN + 1（PEC）
            int minLen = 4 + TOTAL_DATA_LEN + 1;
            for (Int32 i = 0; i <= length - minLen; i++)
            {
                // 只判前2个固定字节，后2个是长度（动态）
                if (buff[i] == 0x55 && buff[i + 1] == 0xA1)
                {
                    // 解析下位机发送的长度（与上位机TOTAL_DATA_LEN校验）
                    Int32 sendLen = (Int32)(buff[i + 2] | (buff[i + 3] << 8));
                    if (sendLen != TOTAL_DATA_LEN)
                    {
                        continue; // 长度不匹配，跳过
                    }
                    // 后续PEC校验逻辑不变
                    for (UInt16 j = (UInt16)(i + 4); j < (UInt16)(i + TOTAL_DATA_LEN + 4); j++)
                    {
                        pec += buff[j];
                    }
                    pec = (byte)pec;
                    if (buff[i + TOTAL_DATA_LEN + 4] == pec)
                    {
                        offset = i;
                        return offset;
                    }
                }
            }
            return offset;
        }

        //private void timer1_Tick(object sender, EventArgs e)
        //{

        //    //if (Settings.Instance != null)
        //    //{
        //    //    f_Configuration.button3_Click(sender,e);
        //    //}

        //    if (ReadFlash == 0)
        //    {
        //        f_Configuration.button3_Click(sender, e);
        //        ReadFlash = 1;
        //    }

        //    byte[] serialbuff =  new byte [32768];
        //    Int32 comRcvCount = serialPort1.BytesToRead;
        //    if (comRcvCount >= (1500+5))
        //    {
        //        serialPort1.Read(serialbuff, 0, comRcvCount);
        //        Int32 offset = handleEchoData(serialbuff, comRcvCount);
        //        if (offset != int.MaxValue)
        //        {
        //            battVolt    = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 0] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 1] << 8));
        //            ptat        = ( Int16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 2] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 3] << 8));
        //            blindTime   = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 4] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 5] << 8));
        //            EchoHigh   = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 6] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 7] << 8));
        //            EchoWidth   = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 8] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 9] << 8));
        //            distance    = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN +10] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN +11] << 8));
        //            EchoPos = (UInt16)(((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 12] << 0) + ((UInt32)serialbuff[offset + 4 + ECHO_DATA_LEN + 13] << 8));

        //            for (UInt16 i = 0; i < ECHO_DATA_LEN; i++)
        //            {
        //                echo_data[i] = serialbuff[offset + 4 + i];
        //            }

        //            displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance, EchoPos);
        //        }
        //    }
        //    //displayCurve(data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance);

        //    UInt16 length = 1500;
        //    byte[] payload = new byte[5];
        //    payload[0] = CMD_HEAD;
        //    payload[1] = ECHO_CMD.START_TEST;
        //    payload[2] = (byte)(length >> 0);
        //    payload[3] = (byte)(length >> 8);
        //    payload[4] = 0;

        //    try
        //    {
        //        serialPort1.DiscardInBuffer();
        //        if (checkBox2.Checked == true)
        //        {
        //            serialPort1.Write(payload, 0, payload.Length);
        //        }
        //        else
        //        {
        //            serialPort1.Write(payload, 0, payload.Length - 1);
        //        }
        //    }catch{
        //        MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }

        //}

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 保留原有ReadFlash逻辑
            if (ReadFlash == 0)
            {
                f_Configuration.button3_Click(sender, e);
                ReadFlash = 1;
            }

            try // 增加全局异常捕获，和button1_Click保持一致
            {
                byte[] serialbuff = new byte[32768];
                Int32 comRcvCount = serialPort1.BytesToRead;

                // 1. 替换硬编码1500为宏定义TOTAL_DATA_LEN，和button1_Click对齐
                if (comRcvCount >= (TOTAL_DATA_LEN + 5))
                {
                    serialPort1.Read(serialbuff, 0, comRcvCount);
                    Int32 offset = handleEchoData(serialbuff, comRcvCount);

                    if (offset != int.MaxValue)
                    {
                        // 2. 完全同步button1_Click的解析逻辑（按下位机存储位置解析）
                        // blindTime：下位机ENVELOPE_CNT-8、-7
                        blindTime = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 8)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 7)] << 8));
                        // EchoHigh：下位机ENVELOPE_CNT-6、-5
                        EchoHigh = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 6)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 5)] << 8));
                        // EchoWidth：下位机ENVELOPE_CNT-4、-3
                        EchoWidth = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 4)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 3)] << 8));
                        // distance：下位机ENVELOPE_CNT-2、-1
                        distance = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 2)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 1)] << 8));
                        // EchoPos：下位机ENVELOPE_CNT-14、-13
                        EchoPos = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 14)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 13)] << 8));
                        // 电压/温度（补充的解析位）
                        battVolt = (UInt16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 12)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 11)] << 8));
                        ptat = (Int16)(serialbuff[offset + 4 + (TOTAL_DATA_LEN - 10)] + (serialbuff[offset + 4 + (TOTAL_DATA_LEN - 9)] << 8));

                        // 波形数据解析（0 ~ ECHO_DATA_LEN-1 → 和button1_Click一致）
                        for (UInt16 i = 0; i < ECHO_DATA_LEN; i++)
                        {
                            echo_data[i] = serialbuff[offset + 4 + i];
                        }

                        // 刷新曲线显示
                        displayCurve(echo_data, echo_threshold, ECHO_DATA_LEN, battVolt, ptat, blindTime, EchoHigh, EchoWidth, distance, EchoPos);
                    }
                }

                // 3. 发送测试指令（同步button1_Click的payload构造逻辑）
                UInt16 length = TOTAL_DATA_LEN; // 替换硬编码1500为宏定义
                byte[] payload = new byte[5];
                payload[0] = CMD_HEAD;
                payload[1] = ECHO_CMD.START_TEST;
                payload[2] = (byte)(length >> 0);
                payload[3] = (byte)(length >> 8);
                payload[4] = 0;

                serialPort1.DiscardInBuffer();
                if (checkBox2.Checked == true)
                {
                    serialPort1.Write(payload, 0, payload.Length);
                }
                else
                {
                    serialPort1.Write(payload, 0, payload.Length - 1);
                }
            }
            catch
            {
                // 4. 统一异常提示，和button1_Click保持一致
                MessageBox.Show("USB serial port communication error, please go to Menu:\"Settings->USB COM Settings\" to select the right Serial Port!", "USB Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exportToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string str = null;

                str = "Echo_data\tThreshold\tBATT(mV)\tPTAT(C)\tBlindTime(us)\tBlindZone(cm)\tEchoHigh\tMaxEchoWidth\tDistance(cm)\r\n";
                str += " \t \t"+ battVolt.ToString() +"\t" + ptat.ToString() + "\t" + blindTime.ToString() + "\t" + blindZone.ToString() + "\t" + EchoHigh.ToString() + "\t" + EchoWidth.ToString() + "\t" + distance.ToString() + "\r\n";

                for (int i = 0; i < ECHO_DATA_LEN; i++)
                {
                    str += echo_data[i].ToString()+"\t" + echo_threshold[i].ToString() + "\r\n";
                }

                if (File.Exists(saveFileDialog1.FileName))
                {
                    System.IO.File.WriteAllText(saveFileDialog1.FileName, string.Empty);
                    System.IO.File.WriteAllText(saveFileDialog1.FileName, str);
                }
                else
                {
                    FileStream myFs = new FileStream(saveFileDialog1.FileName, FileMode.Create);
                    StreamWriter mySw = new StreamWriter(myFs);
                    mySw.Write(str);
                    mySw.Close();
                    myFs.Close();
                }
            }

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                chart1.ChartAreas[0].AxisX.CustomLabels.Clear();
                chart1.ChartAreas[0].AxisX.Title = "Time[ us ]";


                for (int i = 0; i < 601; i++)
                {
                    if ((i % 100) == 0)
                    {
                        CustomLabel label = new CustomLabel();
                        label.Text = (i*25).ToString();
                        label.FromPosition = i-50;
                        label.ToPosition = i+50;
                        //label.GridTicks = GridTickTypes.Gridline;
                        chart1.ChartAreas[0].AxisX.CustomLabels.Add(label);
                    }
                }
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                chart1.ChartAreas[0].AxisX.CustomLabels.Clear();
                chart1.ChartAreas[0].AxisX.Title = "Distance[ cm ]";
                for (int i = 0; i < 1501; i++)
                {
                    if ((i % 100) == 0)
                    {
                        CustomLabel label = new CustomLabel();
                        label.Text = (i * 25*343*100/(2*1000000)).ToString();
                        label.FromPosition = i - 50;
                        label.ToPosition = i + 50;
                        //label.GridTicks = GridTickTypes.Gridline;
                        chart1.ChartAreas[0].AxisX.CustomLabels.Add(label);
                    }
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
