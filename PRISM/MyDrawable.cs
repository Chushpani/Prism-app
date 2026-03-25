using Microsoft.Maui.Graphics;
using PRISM.Models;

public class MyDrawable : IDrawable
{
    public List<ChartDataItem> Data { get; set; } = new List<ChartDataItem>();
    private float _padding = 40;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Data == null || Data.Count == 0)
        {
            return;
        }

        // Настройка области рисования
        float chartWidth = dirtyRect.Width - 2 * _padding;
        float chartHeight = dirtyRect.Height - 2 * _padding;
        float startX = dirtyRect.X + _padding;
        float startY = dirtyRect.Y + _padding;

        // Находим максимальное значение для масштабирования
        int maxScore = Data.Max(d => d.Score);
        int minScore = Data.Min(d => d.Score);

        // Добавляем небольшой запас сверху для лучшего вида
        if (minScore > 0) minScore = 0;
        float scoreRange = maxScore - minScore;
        if (scoreRange == 0) scoreRange = 1;

        // Рисуем фон
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        // Рисуем сетку как в Excel
        DrawGrid(canvas, startX, startY, chartWidth, chartHeight, maxScore, minScore);

        // Рисуем оси
        DrawAxes(canvas, startX, startY, chartWidth, chartHeight);

        // Рисуем столбцы диаграммы
        DrawBars(canvas, startX, startY, chartWidth, chartHeight, maxScore, minScore);

        // Рисуем подписи данных
        DrawDataLabels(canvas, startX, startY, chartWidth, chartHeight, maxScore, minScore);
    }

    private void DrawGrid(ICanvas canvas, float startX, float startY, float width, float height, int maxScore, int minScore)
    {
        canvas.StrokeColor = Colors.LightGray;
        canvas.StrokeSize = 1;
        canvas.StrokeDashPattern = new float[] { 5, 5 };

        // Горизонтальные линии сетки
        int gridLinesCount = 5;
        for (int i = 0; i <= gridLinesCount; i++)
        {
            float y = startY + (height / gridLinesCount) * i;
            canvas.DrawLine(startX, y, startX + width, y);

            // Подписи значений по оси Y
            float scoreValue = maxScore - (maxScore - minScore) * i / gridLinesCount;
            canvas.FontColor = Colors.DarkGray;
            canvas.FontSize = 11;
            canvas.DrawString($"{scoreValue:F0}",
                startX - 35, y - 7, 30, 14,
                HorizontalAlignment.Right, VerticalAlignment.Center);
        }

        // Вертикальные линии сетки
        int barCount = Data.Count;
        for (int i = 0; i <= barCount; i++)
        {
            float x = startX + (width / barCount) * i;
            canvas.DrawLine(x, startY, x, startY + height);
        }

        canvas.StrokeDashPattern = null;
    }

    private void DrawAxes(ICanvas canvas, float startX, float startY, float width, float height)
    {
        canvas.StrokeColor = Colors.Black;
        canvas.StrokeSize = 2;

        // Ось X
        canvas.DrawLine(startX, startY + height, startX + width, startY + height);

        // Ось Y
        canvas.DrawLine(startX, startY, startX, startY + height);

        // Подписи оси X
        canvas.FontColor = Colors.Black;
        canvas.FontSize = 11;
        float barWidth = width / Data.Count;

        for (int i = 0; i < Data.Count; i++)
        {
            float x = startX + barWidth * i + barWidth / 2;
            canvas.DrawString(Data[i].Name,
                x - 40, startY + height + 5, 80, 25,
                HorizontalAlignment.Center, VerticalAlignment.Top);
        }

        // Название оси Y
        canvas.SaveState();
        canvas.Rotate(270, startX - 30, startY + height / 2);
        canvas.FontSize = 12;
        canvas.FontColor = Colors.DarkGray;
        canvas.DrawString("Цена руб.", startX - 35, startY + height / 2 - 10, 70, 20,
            HorizontalAlignment.Center, VerticalAlignment.Center);
        canvas.RestoreState();
    }

    private void DrawBars(ICanvas canvas, float startX, float startY, float width, float height, int maxScore, int minScore)
    {
        float barWidth = width / Data.Count;
        float scoreRange = maxScore - minScore;

        for (int i = 0; i < Data.Count; i++)
        {
            // Вычисляем высоту столбца
            float barHeight = ((Data[i].Score - minScore) / scoreRange) * height;

            if (barHeight <= 0) continue;

            // Позиция столбца с отступами
            float x = startX + barWidth * i + 5;
            float y = startY + height - barHeight;
            float actualBarWidth = barWidth - 10;

            // Градиентная заливка как в Excel
            var gradient = new LinearGradientBrush
            {
                StartPoint = new Point(x, y),
                EndPoint = new Point(x + actualBarWidth, y + barHeight),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop { Color = Color.FromArgb("#FF6B9FFF"), Offset = 0 },
                    new GradientStop { Color = Color.FromArgb("#FF2E5E9E"), Offset = 1 }
                }
            };

            canvas.SetFillPaint(gradient, new RectF(x, y, actualBarWidth, barHeight));
            canvas.FillRectangle(x, y, actualBarWidth, barHeight);

            // Обводка столбца
            canvas.StrokeColor = Color.FromArgb("#FF1E3E6E");
            canvas.StrokeSize = 1;
            canvas.DrawRectangle(x, y, actualBarWidth, barHeight);

            // Добавляем блик для объема
            canvas.StrokeColor = Colors.White.WithAlpha(0.3f);
            canvas.StrokeSize = 1;
            canvas.DrawLine(x + 2, y + 2, x + actualBarWidth - 2, y + 2);
        }
    }

    private void DrawDataLabels(ICanvas canvas, float startX, float startY, float width, float height, int maxScore, int minScore)
    {
        float barWidth = width / Data.Count;
        float scoreRange = maxScore - minScore;

        canvas.FontSize = 11;
        canvas.FontColor = Colors.DarkBlue;

        for (int i = 0; i < Data.Count; i++)
        {
            float barHeight = ((Data[i].Score - minScore) / scoreRange) * height;
            float x = startX + barWidth * i + barWidth / 2;
            float y = startY + height - barHeight - 8;

            if (barHeight > 0)
            {

                // Подпись значения
                canvas.FontColor = Colors.DarkBlue;
                canvas.DrawString($"{Data[i].Score} руб.",
                    x - 40, y - 10, 80, 20,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }
    }
}
