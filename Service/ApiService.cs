using Frontend.Models;
using System.Net.Http.Headers;

namespace Frontend.Service
{
    public class ApiService
    {
        private readonly HttpClient _client;

        public ApiService()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7209/api/Student/")
            };
        }
        public string BaseAddressTrimmed => _client.BaseAddress?.ToString().TrimEnd('/') ?? "";
        public string ApiHost => _client.BaseAddress?.ToString().TrimEnd('/')?.Replace("/api/Student", "") ?? "";


        public async Task<List<Student>> GetAll()
        {
            return await _client.GetFromJsonAsync<List<Student>>("") ?? new List<Student>();
        }

        public async Task<Student?> GetById(int id)
        {
            return await _client.GetFromJsonAsync<Student>(id.ToString());
        }

        public async Task<string> Create(Student s)
        {
            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(s.Name ?? ""), "Name");
            form.Add(new StringContent(s.Age.ToString()), "Age");
            form.Add(new StringContent(s.DateOfBirth.ToString("yyyy-MM-dd")), "DateOfBirth");
            form.Add(new StringContent(s.Address ?? ""), "Address");
            form.Add(new StringContent(s.State ?? ""), "State");
            form.Add(new StringContent(s.PhoneNumber ?? ""), "PhoneNumber");
            form.Add(new StringContent(s.Subjects ?? ""), "Subjects");

            if (s.PhotoFile != null && s.PhotoFile.Length > 0)
            {
                var file = new StreamContent(s.PhotoFile.OpenReadStream());
                file.Headers.ContentType = new MediaTypeHeaderValue(s.PhotoFile.ContentType);
                form.Add(file, "Photo", s.PhotoFile.FileName);
            }

            var res = await _client.PostAsync("", form);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> Update(int id, Student s)
        {
            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(s.Name ?? ""), "Name");
            form.Add(new StringContent(s.Age.ToString()), "Age");
            form.Add(new StringContent(s.DateOfBirth.ToString("yyyy-MM-dd")), "DateOfBirth");
            form.Add(new StringContent(s.Address ?? ""), "Address");
            form.Add(new StringContent(s.State ?? ""), "State");
            form.Add(new StringContent(s.PhoneNumber ?? ""), "PhoneNumber");
            form.Add(new StringContent(s.Subjects ?? ""), "Subjects");

            if (s.PhotoFile != null && s.PhotoFile.Length > 0)
            {
                var file = new StreamContent(s.PhotoFile.OpenReadStream());
                file.Headers.ContentType = new MediaTypeHeaderValue(s.PhotoFile.ContentType);
                form.Add(file, "Photo", s.PhotoFile.FileName);
            }

            var res = await _client.PutAsync(id.ToString(), form);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> Delete(int id)
        {
            var res = await _client.DeleteAsync(id.ToString());
            return await res.Content.ReadAsStringAsync();
        }
    }
}
