using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace AIChatbot
{
    public partial class Form1 : Form
    {
        private TextBox txtInput;
        private Button btnAnalyze;
        private RichTextBox rtxtResult;
        private Label lblStatus;

        private MLContext mlContext;
        private ITransformer model;
        private PredictionEngine<SentimentData, SentimentPrediction> predictionEngine;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            LoadModel();
        }

        private void SetupUI()
        {
            this.Text = "🔍 AI Sentiment Analyzer";
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 40);

            // Title
            var lblTitle = new Label
            {
                Text = "🔍 AI Sentiment Analyzer",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                Size = new Size(660, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Input
            var lblInput = new Label
            {
                Text = "Enter your text:",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(20, 80),
                Size = new Size(660, 25)
            };

            txtInput = new TextBox
            {
                Location = new Point(20, 110),
                Size = new Size(660, 100),
                Font = new Font("Segoe UI", 11),
                Multiline = true,
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Analyze Button
            btnAnalyze = new Button
            {
                Text = "🔍 Analyze Sentiment",
                Location = new Point(20, 220),
                Size = new Size(660, 45),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnAnalyze.Click += BtnAnalyze_Click;

            // Result
            var lblResult = new Label
            {
                Text = "Analysis Result:",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.White,
                Location = new Point(20, 280),
                Size = new Size(660, 25)
            };

            rtxtResult = new RichTextBox
            {
                Location = new Point(20, 310),
                Size = new Size(660, 150),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(50, 50, 55),
                ForeColor = Color.White,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Status
            lblStatus = new Label
            {
                Text = "✅ Ready | Type text and click Analyze",
                Location = new Point(20, 470),
                Size = new Size(660, 30),
                ForeColor = Color.LightGreen,
                Font = new Font("Segoe UI", 9)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInput);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnAnalyze);
            this.Controls.Add(lblResult);
            this.Controls.Add(rtxtResult);
            this.Controls.Add(lblStatus);
        }

        private void LoadModel()
        {
            mlContext = new MLContext();

            // Load dataset from CSV
            var data = mlContext.Data.LoadFromTextFile<SentimentData>(
                path: "sentiment_data.csv",
                hasHeader: true,
                separatorChar: ',');

            // Build pipeline
            var pipeline = mlContext.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                .Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression());

            // Train model
            model = pipeline.Fit(data);

            // Create prediction engine
            predictionEngine = mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);

            lblStatus.Text = "✅ Model loaded from CSV dataset!";
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter some text!", "Input Required");
                return;
            }

            lblStatus.Text = "🤔 Analyzing...";
            lblStatus.ForeColor = Color.Yellow;

            // Predict sentiment
            var prediction = predictionEngine.Predict(new SentimentData { Text = input });

            string sentiment = prediction.Prediction ? "😊 POSITIVE" : "😞 NEGATIVE";
            float confidence = prediction.Probability * 100;

            rtxtResult.Clear();
            rtxtResult.SelectionColor = prediction.Prediction ? Color.LightGreen : Color.Salmon;
            rtxtResult.AppendText($"📊 Sentiment: {sentiment}\n\n");
            rtxtResult.AppendText($"📈 Confidence: {confidence:F2}%\n\n");
            rtxtResult.AppendText($"💡 Analysis: ");
            rtxtResult.AppendText(prediction.Prediction ?
                "The text expresses positive sentiment. Great!" :
                "The text expresses negative sentiment. Hope things improve!");

            lblStatus.Text = "✅ Analysis complete!";
            lblStatus.ForeColor = Color.LightGreen;
        }
    }

    // Data classes
    public class SentimentData
    {
        public string Text { get; set; }
        public bool Label { get; set; }
    }

    public class SentimentPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }
        public float Probability { get; set; }
    }
}