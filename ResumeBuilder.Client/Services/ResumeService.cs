using Microsoft.AspNetCore.Components.Forms;
using ResumeBuilder.Client.Models;
using System.Linq.Expressions;

namespace ResumeBuilder.Client.Services
{
    public class ResumeService
    {
        private ResumeData _currentResume = new();

        public ResumeData CurrentResume
        {
            get => _currentResume;
            set
            {
                _currentResume = value;
                NotifyStateChanged();
            }
        }

        public event Action? OnChange;

        public void NotifyStateChanged() => OnChange?.Invoke();

        public void UpdateField<T>(Expression<Func<ResumeData, T>> propertySelector, T value)
        {
            var propertyName = ((MemberExpression)propertySelector.Body).Member.Name;
            var property = typeof(ResumeData).GetProperty(propertyName);
            property?.SetValue(_currentResume, value);
            NotifyStateChanged();

        }

        public void UpdateListField<T>(Expression<Func<ResumeData, List<T>>> listSelector, int index, T value)
        {
            var list = listSelector.Compile()(_currentResume);

            while (list.Count <= index)
            {
                list.Add(default!);
            }

            list[index] = value;
            NotifyStateChanged();
        }

        public async Task UpdatePhoto(IBrowserFile file)
        {
            try
            {
                using var memoryStream = new MemoryStream();
                await file.OpenReadStream().CopyToAsync(memoryStream);
                _currentResume.PhotoUrl = $"data:{file.ContentType};base64,{Convert.ToBase64String(memoryStream.ToArray())}";
                NotifyStateChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки фото: {ex.Message}");
                throw; 
            }
        }
    }
}
