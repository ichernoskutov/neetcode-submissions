public class Solution {

    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach (var str in strs){
            builder.Append($"{str.Length} {str}");
        }

        return builder.ToString();
    }

    public List<string> Decode(string s) {
        var res = new List<string>();
        var offset = 0;
        while (offset < s.Length){
            var chunkLengthString = s[offset..].Split(" ").FirstOrDefault();
            if (!int.TryParse(chunkLengthString, out var chunkLength)){
                throw new ArgumentOutOfRangeException("Chunk length must be an int");
            }

            var chunk = s.Substring(offset + chunkLengthString.Length + 1, chunkLength);
            res.Add(chunk);

            offset += chunkLength + chunkLengthString.Length + 1;
        }

        return res;
   }
}
