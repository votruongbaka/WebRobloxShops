using System.Net;
using System.Security.Cryptography;
using System.Text;

public class VnPayLibrary
{
    private SortedList<string, string> _requestData = new SortedList<string, string>();
    private SortedList<string, string> _responseData = new SortedList<string, string>();

    public void AddRequestData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _requestData.Add(key, value);
        }
    }

    public void AddResponseData(string key, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _responseData.Add(key, value);
        }
    }

    public string GetResponseData(string key)
    {
        return _responseData.TryGetValue(key, out var data) ? data : string.Empty;
    }

    public string CreateRequestUrl(string baseUrl, string vnp_HashSecret)
{
    StringBuilder data = new StringBuilder();
    StringBuilder hashData = new StringBuilder();

    // SortedList tự sắp xếp tham số A-Z
    foreach (KeyValuePair<string, string> kv in _requestData)
    {
        if (!string.IsNullOrEmpty(kv.Value))
        {
            // QueryString để gửi đi (Dấu cách thành dấu +)
            data.Append(WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value) + "&");
            
            // Dữ liệu để tạo chữ ký (VNPay yêu cầu dấu cách phải là %20)
            hashData.Append(kv.Key + "=" + WebUtility.UrlEncode(kv.Value).Replace("+", "%20") + "&");
        }
    }

    string queryString = data.ToString().TrimEnd('&');
    string rawHash = hashData.ToString().TrimEnd('&');
    
    // Tạo chữ ký HMACSHA512
    string vnp_SecureHash = HmacSHA512(vnp_HashSecret, rawHash);
    
    // Nối vào URL cuối cùng
    return baseUrl + "?" + queryString + "&vnp_SecureHash=" + vnp_SecureHash;
}

    public bool ValidateSignature(string inputHash, string secretKey)
    {
        StringBuilder data = new StringBuilder();
        foreach (KeyValuePair<string, string> kv in _responseData)
        {
            if (!string.IsNullOrEmpty(kv.Value) && kv.Key != "vnp_SecureHash")
            {
                data.Append(kv.Key + "=" + WebUtility.UrlEncode(kv.Value).Replace("+", "%20") + "&");
            }
        }
        string signData = data.ToString().TrimEnd('&');
        string checkHash = HmacSHA512(secretKey, signData);

        return checkHash.Equals(inputHash, StringComparison.InvariantCultureIgnoreCase);
    }

    private string HmacSHA512(string key, string inputData)
    {
        var hash = new StringBuilder();
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        byte[] inputBytes = Encoding.UTF8.GetBytes(inputData);
        using (var hmac = new HMACSHA512(keyBytes))
        {
            byte[] hashValue = hmac.ComputeHash(inputBytes);
            foreach (var theByte in hashValue)
            {
                hash.Append(theByte.ToString("x2"));
            }
        }
        return hash.ToString();
    }
}