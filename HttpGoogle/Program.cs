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
            ////  1.HttpClient  GET-запит до Google Books API 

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
            //2. WebClient POST

            //WebClient client = new WebClient();

            //string textToUpload = "User=Oleg&passwd=1234";
            //string urlString = "https://httpbin.org/post";

            //string response = client.UploadString(urlString, "POST", textToUpload);

            //Console.WriteLine("Ответ сервера:");
            //Console.WriteLine(response);
            //client.Dispose();

            ////////////////////////////////////////////////////////////////////////////////
            ////3.WebClient Get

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


        }

    }
    
}

