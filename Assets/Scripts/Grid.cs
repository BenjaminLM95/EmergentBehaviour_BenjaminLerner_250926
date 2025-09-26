using NUnit.Framework;
using UnityEngine;

public class Grid 
{

    static public int cellWidth;
    static public int cellHeight;

    static public int[,] cellIndex;
        
    public Grid(int w, int h) 
    {
        cellWidth = w;
        cellHeight = h;
        cellIndex = new int[w, h];
        InitializeGrid();

    }

    public void InitializeGrid() 
    {
        int indexN = 0; 

        for (int j = 0; j < cellIndex.GetLength(1); j++) 
        {
            for(int i = 0; i < cellIndex.GetLength(0); i++) 
            {
                cellIndex[i, j] = indexN; 
                indexN++;
            }
        }
    }

    public int getCellIndex(Vector2 position) 
    {
        int xPos = (int)position.x;
        int yPos = (int)position.y;

        return xPos + yPos * cellHeight;
    }
}

public class GridChecker 
{
    public int _cellWidth; 
    public int _cellHeight;

    
}
