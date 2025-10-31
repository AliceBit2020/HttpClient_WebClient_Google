using System.Net.Http.Headers;
using System.Text;

namespace HttpClient_Form_Json
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            //////////////////////////////////////////////////////////////////////
            /// 1. GET-запит до httpbin.org  JSON
            /// 


            //  Створюємо HttpClient
            using HttpClient client = new HttpClient();

            ////  Встановлюємо заголовки запиту
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")); // приклад заголовка Accept
            client.DefaultRequestHeaders.Add("User-Agent", "HttpClient_Form_Json"); // приклад кастомного заголовка

            // Адреса для запиту
            string url = "https://httpbin.org/get"; // сервіс для тестування HTTP

            try
            {
                //  Відправка GET-запиту
                HttpResponseMessage response = await client.GetAsync(url);

                //  Виводимо статус код
                Console.WriteLine($"Status Code: {response.StatusCode}\n");

                //  Виводимо заголовки відповіді
                Console.WriteLine("Response Headers:");
                foreach (var header in response.Headers)
                {
                    Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
                }

                //  Виводимо заголовки контенту
                Console.WriteLine("\nContent Headers:");
                foreach (var header in response.Content.Headers)
                {
                    Console.WriteLine($"{header.Key}: {string.Join(", ", header.Value)}");
                }

                // Зчитування тіла відповіді
                string content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"\nResponse Body:\n{content}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            //////////////////////////////////////////////////////////////////////////////
            // //  2.1 POST-запит до httpbin.org   данні форми

            //HttpClient client = new HttpClient();
            //Console.WriteLine("POST-запит");
            //string postUrl = "https://httpbin.org/post";
            //string postData = "User=Oleg & passwd= 1234";

            //var content = new StringContent(postData, Encoding.UTF8, "application/x-www-form-urlencoded");  //"application/x-www-form-urlencoded" це стандарт MIME-типу, який з’явився ще разом із HTML-формами
            ////MIME = Multipurpose Internet Mail Extensions
            ////(багатоцільові інтернет - розширення для пошти)

            ////Спочатку стандарт створили для передачі файлів у електронній пошті, але згодом він став універсальним способом описувати тип вмісту(контенту) в інтернет-протоколах — зокрема, у HTTP


            //HttpResponseMessage postResponse = await client.PostAsync(postUrl, content);
            //string postResult = await postResponse.Content.ReadAsStringAsync();

            //Console.WriteLine("Статус відповіді: " + postResponse.StatusCode);
            //Console.WriteLine("Перші 300 символів відповіді:");
            //Console.WriteLine(postResult.Substring(0, Math.Min(postResult.Length, 3000)));
            //client.Dispose();

            ////////////////////////////////////////////////////////////////////////////////
            ///2.2 POST-запит до httpbin.org  JSON
            ///

            //using (HttpClient client = new HttpClient())
            //{
            //    Console.WriteLine("POST-запит у форматі JSON");

            //    string postUrl = "https://httpbin.org/post";

            //    // Дані у форматі JSON
            //    string jsonData = "{\"User\":\"Oleg\", \"passwd\":\"1234\"}";

            //    // Вказуємо, що контент — JSON
            //    var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            //    // Відправляємо запит
            //    HttpResponseMessage response = await client.PostAsync(postUrl, content);
            //    string result = await response.Content.ReadAsStringAsync();

            //    Console.WriteLine("Статус відповіді: " + response.StatusCode);
            //    Console.WriteLine("Перші 300 символів відповіді:");
            //    Console.WriteLine(result.Substring(0, Math.Min(result.Length, 300)));
            //}




        }
    }
}
