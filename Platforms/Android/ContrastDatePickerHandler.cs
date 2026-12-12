using Android.App;
using Android.Content;
using Microsoft.Maui.Handlers;
namespace Dating.Platforms.Android
{
    public class ContrastDatePickerHandler : DatePickerHandler
    {
        protected override DatePickerDialog CreateDatePickerDialog(int year, int month, int day)
        {
            var dialog = base.CreateDatePickerDialog(year, month, day);
            dialog.ShowEvent += (_, _) =>
            {
                var color = global::Android.Graphics.Color.ParseColor("#B6A1FF");
                dialog.GetButton((int)DialogButtonType.Positive)?.SetTextColor(color);
                dialog.GetButton((int)DialogButtonType.Negative)?.SetTextColor(color);
            };
            return dialog;
        }
    }
}
