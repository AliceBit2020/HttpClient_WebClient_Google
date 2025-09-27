using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace HttpGoogle
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ////////////////////////////////////////////////////////////////////////////
            ////  1. GET-запит до Google Books API 

            ///DZ   розпарсити json витягнути title, description!!!!!!!!!!!!!!!!!!!!!!

            //HttpClient client = new HttpClient();
            //string getUrl = "https://www.googleapis.com/books/v1/volumes?q=harry+potter";

            //HttpResponseMessage getResponse = await client.GetAsync(getUrl);
            //string getResult = await getResponse.Content.ReadAsStringAsync();

            //Console.WriteLine("Статус відповіді: " + getResponse.StatusCode);
            //Console.WriteLine("Перші 300 символів відповіді:");
            //Console.WriteLine(getResult.Substring(0, Math.Min(getResult.Length, 3000)));
            //Console.WriteLine();

            //////////////////////////////////////////////////////////////////////////////
            // //  2. POST-запит до httpbin.org 

            //Console.WriteLine("POST-запит");
            //string postUrl = "https://httpbin.org/post";
            //string postData = "User=Oleg & passwd= 1234";

            //var content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");

            //HttpResponseMessage postResponse = await client.PostAsync(postUrl , content);
            //string postResult = await postResponse.Content.ReadAsStringAsync();

            //Console.WriteLine("Статус відповіді: " + postResponse.StatusCode);
            //Console.WriteLine("Перші 300 символів відповіді:");
            //Console.WriteLine(postResult.Substring(0, Math.Min(postResult.Length, 3000)));

            //////////////////////////////////////////////////////////////////////////////
            //3. WebClient Post

            //WebClient client = new WebClient();

            //string textToUpload = "User=Vasia&passwd=okna";
            //string urlString = "https://httpbin.org/post";

            //string response = client.UploadString(urlString, "POST", textToUpload);

            //Console.WriteLine("Ответ сервера:");
            //Console.WriteLine(response);
            //client.Dispose();

            ////////////////////////////////////////////////////////////////////////////////
            ////4.WebClient Get

            //using (WebClient client_get = new WebClient())
            //{
            //    // 1. GET-запит до Google Books API
            //    string getUrl = "https://www.googleapis.com/books/v1/volumes?q=harry+potter";

            //    try
            //    {
            //        string getResult = client_get.DownloadString(getUrl);

            //        Console.WriteLine("Статус відповіді: 200 (OK)"); // WebClient не дає напряму StatusCode
            //        Console.WriteLine("Перші 300 символів відповіді:");
            //        Console.WriteLine(getResult.Substring(0, Math.Min(getResult.Length, 300)));
            //        Console.WriteLine();
            //    }
            //    catch (WebException ex)
            //    {
            //        Console.WriteLine("Помилка запиту: " + ex.Message);
            //    }
            //}


            //////////////////////////////////////////////////////////////////////////////////////////

            //// 1. Створюємо HttpClient
            using HttpClient client = new HttpClient();

            //// 2. Встановлюємо заголовки запиту
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")); // приклад заголовка Accept
            client.DefaultRequestHeaders.Add("User-Agent", "LearningHttpClient/1.0"); // приклад кастомного заголовка

            //// 3. Адреса для запиту
            string url = "https://httpbin.org/get"; // сервіс для тестування HTTP

            try
            {
                // 4. Відправка GET-запиту
                HttpResponseMessage response = await client.GetAsync(url);

                // 5. Виводимо статус код
                Console.WriteLine($"Status Code: {response.StatusCode}\n");

                // 6. Виводимо заголовки відповіді
                Console.WriteLine("Response Headers:");
                foreach (var header in response.Headers)
                {
                    Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
                }

                // 7. Виводимо заголовки контенту
                Console.WriteLine("\nContent Headers:");
                foreach (var header in response.Content.Headers)
                {
                    Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
                }

                // 8. Зчитування тіла відповіді
                string content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"\nResponse Body:\n{content}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

        }

    }
    
}

