public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var hashRows = new HashSet<char>[9];
        var hashCols = new HashSet<char>[9];
        var hashSqrs = new HashSet<char>[3, 3];

        for (var i = 0; i < 9; i++){
            hashRows[i] = new HashSet<char>();
            hashCols[i] = new HashSet<char>();
        }

        for (var i = 0; i < 3; i++)
            for (var j = 0; j < 3; j++)
                hashSqrs[i, j] = new HashSet<char>();


        for (var i = 0; i < 9; i++)
        {
            for (var j = 0; j < 9; j++)
            {
                var currentValue = board[i][j];
                if (currentValue == '.')
                    continue;

                var row = i / 3;
                var col = j / 3;
                if (!hashRows[i].Add(currentValue) 
                || !hashCols[j].Add(currentValue)
                || !hashSqrs[row, col].Add(currentValue)
                )
                {
                    return false;
                }
            }
        }

        return true;
    }
}
