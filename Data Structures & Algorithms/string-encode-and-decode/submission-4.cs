public class Solution {

    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach (var str in strs){
            builder.Append(str.Length).Append(' ').Append(str);
        }

        return builder.ToString();
    }

    public List<string> Decode(string s) {
        var res = new List<string>();
        var offset = 0;
        while (offset < s.Length){
            var separator = s.IndexOf(' ', offset);
            var start = separator + 1;
            
            var span = s.AsSpan(offset, separator - offset);
            if (!int.TryParse(span, out var chunkLength)){
                throw new FormatException("Chunk length must be an int");
            }

            var chunk = s.Substring(start, chunkLength);
            res.Add(chunk);

            offset = start + chunkLength;
        }

        return res;
   }
}
