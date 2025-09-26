using UnityEngine;
using Unity.Mathematics;

public class GridData 
{
    public Vector2Int gridSize;
    public float cellSize;
    public float2 min;
    public float2 max;
    public float2 origin; 
}

public class GridCellData 
{
    public float2 worldPosition;
    public int2 gridPosition;
}

public class GridManager : MonoBehaviour
{
    public Vector2Int gridSize;
    public float cellSize;   
    public Vector2 origin;
    public GridData gridData; 

    public static GridManager instance;


    private void Awake()
    {
        instance = this;

        gridData = new GridData
        {
            gridSize = gridSize,
            cellSize = cellSize,
            origin = (float2)origin
        }; 

        SetUpGridCells();
    }

    private void SetUpGridCells() 
    {
        for(int i = 0; i < gridData.gridSize.x; i++) 
        {
            for(int j = 0; j < gridData.gridSize.y; j++) 
            {
                GridCellData data = new GridCellData();

                data.worldPosition = gridData.origin + new float2(i * gridData.cellSize + gridData.cellSize / 2f, j * gridData.cellSize + gridData.cellSize / 2f);

                data.gridPosition = new int2(i, j); 
            }
        }

        gridData.min = gridData.origin;
        gridData.max = gridData.origin + new float2(gridData.gridSize.x * gridData.cellSize, gridData.gridSize.y * gridData.cellSize); 
            
    }

    
    
}
