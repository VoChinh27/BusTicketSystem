using BusTicket.Shared.DTOs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BusTicket.Web.Services
{
    public class ApiGatewayService
    {
        private readonly IHttpClientFactory _clientFactory;

        public ApiGatewayService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // --- ĐÃ SỬA: Đổi kiểu trả về để lấy được cả Token và Role ---
        // ĐÃ SỬA: Khai báo trả về 3 biến (Token, Role, UserId)
        public async Task<(string Token, string Role, int UserId)> Login(string username, string password)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var res = await client.PostAsJsonAsync("http://localhost:5001/api/auth/login", new LoginDto { Username = username, Password = password });
                var content = await res.Content.ReadAsStringAsync();

                if (res.IsSuccessStatusCode)
                {
                    dynamic tokenObj = JsonConvert.DeserializeObject(content);

                    string token = tokenObj.token ?? tokenObj.Token;
                    string role = tokenObj.role ?? tokenObj.Role;

                    // Đọc UserId thật từ kết quả API trả về
                    int userId = tokenObj.userId ?? tokenObj.UserId ?? 0;

                    // Trả về đủ 3 giá trị
                    return (token, role, userId);
                }
                return (null, null, 0); // Trả về 0 nếu đăng nhập thất bại
            }
            catch { return (null, null, 0); }
        }

        public async Task<List<ScheduleDto>> GetSchedules()
        {
            var client = _clientFactory.CreateClient();
            try
            {
                return await client.GetFromJsonAsync<List<ScheduleDto>>("http://localhost:5002/api/schedule");
            }
            catch
            {
                return new List<ScheduleDto>(); // Trả về list rỗng nếu lỗi kết nối
            }
        }

        public async Task<bool> BookTicket(int scheduleId, int customerId)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var dto = new BookingRequestDto { CustomerId = customerId, ScheduleId = scheduleId, SeatNumber = 1 };
                var res = await client.PostAsJsonAsync("http://localhost:5004/api/ticket", dto);
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        // Lấy 1 chuyến xe (Dùng để hiển thị lên form Sửa)
        public async Task<ScheduleDto> GetScheduleById(int id)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                return await client.GetFromJsonAsync<ScheduleDto>($"http://localhost:5002/api/schedule/{id}");
            }
            catch { return null; }
        }

        // Tạo mới
        public async Task<bool> CreateSchedule(ScheduleDto dto)
        {
            var client = _clientFactory.CreateClient();
            var res = await client.PostAsJsonAsync("http://localhost:5002/api/schedule", dto);
            return res.IsSuccessStatusCode;
        }

        // Sửa
        public async Task<bool> UpdateSchedule(int id, ScheduleDto dto)
        {
            var client = _clientFactory.CreateClient();
            var res = await client.PutAsJsonAsync($"http://localhost:5002/api/schedule/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        // Xóa
        public async Task<bool> DeleteSchedule(int id)
        {
            var client = _clientFactory.CreateClient();
            var res = await client.DeleteAsync($"http://localhost:5002/api/schedule/{id}");
            return res.IsSuccessStatusCode;
        }

        // 1. Lấy danh sách ghế đã có người đặt
        public async Task<List<int>> GetBookedSeats(int scheduleId)
        {
            var client = _clientFactory.CreateClient();
            try { return await client.GetFromJsonAsync<List<int>>($"http://localhost:5004/api/ticket/schedule/{scheduleId}/booked-seats"); }
            catch { return new List<int>(); }
        }

        // 2. Sửa hàm BookTicket cũ để nhận thêm tham số SeatNumber
        public async Task<bool> BookTicket(int scheduleId, int customerId, int seatNumber)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var dto = new BookingRequestDto { CustomerId = customerId, ScheduleId = scheduleId, SeatNumber = seatNumber };
                var res = await client.PostAsJsonAsync("http://localhost:5004/api/ticket", dto);
                return res.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        // 3. Lấy lịch sử vé (Kết hợp TicketService và ScheduleService)
        public async Task<List<dynamic>> GetHistory(int customerId)
        {
            var client = _clientFactory.CreateClient();
            var result = new List<dynamic>();
            try
            {
                // Gọi TicketService lấy danh sách vé
                var tickets = await client.GetFromJsonAsync<List<TicketDto>>($"http://localhost:5004/api/ticket/history/{customerId}");
                if (tickets != null)
                {
                    foreach (var t in tickets)
                    {
                        // Gọi ScheduleService lấy tên tuyến đường
                        var s = await GetScheduleById(t.ScheduleId);
                        result.Add(new
                        {
                            TicketId = t.Id,
                            RouteName = s?.RouteName ?? "N/A",
                            SeatNumber = t.SeatNumber,
                            Price = s?.Price ?? 0,
                            Status = t.Status,
                            BookingDate = t.CreatedDate
                        });
                    }
                }
            }
            catch { }
            return result;
        }
        // Hàm Đăng ký tài khoản
        public async Task<bool> Register(string username, string password, string fullName)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                // Gọi API backend, mặc định gán Role là "User"
                var res = await client.PostAsJsonAsync("http://localhost:5001/api/auth/register",
                    new { Username = username, Password = password, FullName = fullName, Role = "User" });
                return res.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        // Lấy tất cả khách hàng
        public async Task<List<dynamic>> GetAllUsers()
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var res = await client.GetAsync("http://localhost:5001/api/auth/users");
                if (res.IsSuccessStatusCode) return JsonConvert.DeserializeObject<List<dynamic>>(await res.Content.ReadAsStringAsync());
            }
            catch { }
            return new List<dynamic>();
        }

        // Lấy tất cả vé
        public async Task<List<dynamic>> GetAllTickets()
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var res = await client.GetAsync("http://localhost:5004/api/ticket/all");
                if (res.IsSuccessStatusCode) return JsonConvert.DeserializeObject<List<dynamic>>(await res.Content.ReadAsStringAsync());
            }
            catch { }
            return new List<dynamic>();
        }

        // Hàm gọi API Hủy vé
        public async Task<bool> CancelTicket(int ticketId)
        {
            var client = _clientFactory.CreateClient();
            try
            {
                var res = await client.PostAsync($"http://localhost:5004/api/ticket/cancel/{ticketId}", null);
                return res.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}