namespace 六维力数据读取并显示
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint1 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint2 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint3 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint4 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint5 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.DataPoint dataPoint6 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 0D);
            this.Force_chartX = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Force_chartY = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Force_chartZ = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Torque_chartX = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Torque_chartY = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.Torque_chartZ = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnBind = new System.Windows.Forms.Button();
            this.btnRcv = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartZ)).BeginInit();
            this.SuspendLayout();
            // 
            // Force_chartX
            // 
            chartArea1.Name = "ChartArea1";
            this.Force_chartX.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.Force_chartX.Legends.Add(legend1);
            this.Force_chartX.Location = new System.Drawing.Point(288, 12);
            this.Force_chartX.Name = "Force_chartX";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Fx";
            dataPoint1.IsEmpty = true;
            series1.Points.Add(dataPoint1);
            this.Force_chartX.Series.Add(series1);
            this.Force_chartX.Size = new System.Drawing.Size(1600, 170);
            this.Force_chartX.TabIndex = 0;
            this.Force_chartX.Text = "chart1";
            // 
            // Force_chartY
            // 
            chartArea2.Name = "ChartArea1";
            this.Force_chartY.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.Force_chartY.Legends.Add(legend2);
            this.Force_chartY.Location = new System.Drawing.Point(288, 188);
            this.Force_chartY.Name = "Force_chartY";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Fy";
            dataPoint2.IsEmpty = true;
            series2.Points.Add(dataPoint2);
            this.Force_chartY.Series.Add(series2);
            this.Force_chartY.Size = new System.Drawing.Size(1600, 170);
            this.Force_chartY.TabIndex = 1;
            this.Force_chartY.Text = "chart2";
            // 
            // Force_chartZ
            // 
            chartArea3.Name = "ChartArea1";
            this.Force_chartZ.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.Force_chartZ.Legends.Add(legend3);
            this.Force_chartZ.Location = new System.Drawing.Point(288, 370);
            this.Force_chartZ.Name = "Force_chartZ";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Legend = "Legend1";
            series3.Name = "Fz";
            dataPoint3.IsEmpty = true;
            series3.Points.Add(dataPoint3);
            this.Force_chartZ.Series.Add(series3);
            this.Force_chartZ.Size = new System.Drawing.Size(1600, 170);
            this.Force_chartZ.TabIndex = 2;
            this.Force_chartZ.Text = "chart3";
            // 
            // Torque_chartX
            // 
            chartArea4.Name = "ChartArea1";
            this.Torque_chartX.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.Torque_chartX.Legends.Add(legend4);
            this.Torque_chartX.Location = new System.Drawing.Point(288, 541);
            this.Torque_chartX.Name = "Torque_chartX";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Tx";
            dataPoint4.IsEmpty = true;
            series4.Points.Add(dataPoint4);
            this.Torque_chartX.Series.Add(series4);
            this.Torque_chartX.Size = new System.Drawing.Size(1600, 170);
            this.Torque_chartX.TabIndex = 3;
            this.Torque_chartX.Text = "chart4";
            // 
            // Torque_chartY
            // 
            chartArea5.Name = "ChartArea1";
            this.Torque_chartY.ChartAreas.Add(chartArea5);
            legend5.Name = "Legend1";
            this.Torque_chartY.Legends.Add(legend5);
            this.Torque_chartY.Location = new System.Drawing.Point(288, 714);
            this.Torque_chartY.Name = "Torque_chartY";
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Legend = "Legend1";
            series5.Name = "Ty";
            dataPoint5.IsEmpty = true;
            series5.Points.Add(dataPoint5);
            this.Torque_chartY.Series.Add(series5);
            this.Torque_chartY.Size = new System.Drawing.Size(1600, 170);
            this.Torque_chartY.TabIndex = 4;
            this.Torque_chartY.Text = "chart5";
            // 
            // Torque_chartZ
            // 
            chartArea6.Name = "ChartArea1";
            this.Torque_chartZ.ChartAreas.Add(chartArea6);
            legend6.Name = "Legend1";
            this.Torque_chartZ.Legends.Add(legend6);
            this.Torque_chartZ.Location = new System.Drawing.Point(288, 888);
            this.Torque_chartZ.Name = "Torque_chartZ";
            series6.ChartArea = "ChartArea1";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series6.Legend = "Legend1";
            series6.Name = "Tz";
            dataPoint6.IsEmpty = true;
            series6.Points.Add(dataPoint6);
            this.Torque_chartZ.Series.Add(series6);
            this.Torque_chartZ.Size = new System.Drawing.Size(1600, 170);
            this.Torque_chartZ.TabIndex = 5;
            this.Torque_chartZ.Text = "chart6";
            // 
            // btnBind
            // 
            this.btnBind.Location = new System.Drawing.Point(38, 108);
            this.btnBind.Name = "btnBind";
            this.btnBind.Size = new System.Drawing.Size(75, 23);
            this.btnBind.TabIndex = 6;
            this.btnBind.Text = "绑定";
            this.btnBind.UseVisualStyleBackColor = true;
            this.btnBind.Click += new System.EventHandler(this.btnBind_Click);
            // 
            // btnRcv
            // 
            this.btnRcv.Location = new System.Drawing.Point(38, 176);
            this.btnRcv.Name = "btnRcv";
            this.btnRcv.Size = new System.Drawing.Size(75, 23);
            this.btnRcv.TabIndex = 7;
            this.btnRcv.Text = "开始采集";
            this.btnRcv.UseVisualStyleBackColor = true;
            this.btnRcv.Click += new System.EventHandler(this.btnRcv_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(38, 244);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 8;
            this.btnStart.Text = "开始显示";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(38, 312);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 9;
            this.btnStop.Text = "停止显示";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // timer
            // 
            this.timer.Interval = 1;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnRcv);
            this.Controls.Add(this.btnBind);
            this.Controls.Add(this.Torque_chartZ);
            this.Controls.Add(this.Torque_chartY);
            this.Controls.Add(this.Torque_chartX);
            this.Controls.Add(this.Force_chartZ);
            this.Controls.Add(this.Force_chartY);
            this.Controls.Add(this.Force_chartX);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Force_chartZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Torque_chartZ)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart Force_chartX;
        private System.Windows.Forms.DataVisualization.Charting.Chart Force_chartY;
        private System.Windows.Forms.DataVisualization.Charting.Chart Force_chartZ;
        private System.Windows.Forms.DataVisualization.Charting.Chart Torque_chartX;
        private System.Windows.Forms.DataVisualization.Charting.Chart Torque_chartY;
        private System.Windows.Forms.DataVisualization.Charting.Chart Torque_chartZ;
        private System.Windows.Forms.Button btnBind;
        private System.Windows.Forms.Button btnRcv;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Timer timer;
    }
}

