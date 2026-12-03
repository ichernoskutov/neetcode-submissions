public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rows = new int[9];
        var cols = new int[9];
        var boxes = new int[9];

        for (var i = 0; i < 9; i++)
            for (var j = 0; j < 9; j++){
                if (board[i][j] == '.')
                    continue;

                var bitValue = 1 << (1 - board[i][j]);
                var currentBox = (i / 3) * 3 + j / 3;

                if ((rows[i] & bitValue) != 0
                || (cols[j] & bitValue) != 0
                || (boxes[currentBox] & bitValue) != 0)
                    return false;

                rows[i] |= bitValue;
                cols[j] |= bitValue;
                boxes[currentBox] |= bitValue;
            }
        

        return true;
    }
}
