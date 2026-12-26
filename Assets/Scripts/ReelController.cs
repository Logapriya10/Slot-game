using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReelController : MonoBehaviour
{
    [Header("Reel Settings")]
    [SerializeField] private SymbolData[] availableSymbols;
    [SerializeField] private GameObject symbolPrefab;
    [SerializeField] private float symbolSpacing = 1.5f;
    [SerializeField] private float spinSpeed = 18f;

    private readonly List<Transform> spawnedSymbols = new List<Transform>();
    private readonly List<SymbolData> symbolDataList = new List<SymbolData>();
    private bool isSpinning;

    public bool IsSpinning => isSpinning;

    private void Start()
    {
        InitializeReel();
    }

    private void InitializeReel()
    {
        for (int i = 0; i < availableSymbols.Length; i++)
        {
            GameObject obj = Instantiate(symbolPrefab, transform);
            obj.transform.localPosition = new Vector3(0, (i - 1) * symbolSpacing, 0);
            obj.GetComponent<SpriteRenderer>().sprite = availableSymbols[i].icon;

            spawnedSymbols.Add(obj.transform);
            symbolDataList.Add(availableSymbols[i]);
        }
    }

    public void StartSpin()
    {
        isSpinning = true;
    }

    public IEnumerator StopAtSymbol(SymbolType targetSymbol, float delay)
    {
        
        yield return new WaitForSeconds(delay);

        isSpinning = false;

        while (true)
        {
            float step = spinSpeed * Time.deltaTime;
            MoveSymbols(Time.deltaTime);

            for (int i = 0; i < spawnedSymbols.Count; i++)
            {
                float y = spawnedSymbols[i].localPosition.y;

                if (symbolDataList[i].symbolType == targetSymbol && y <= 0f && y > -step)
                {
                    SnapToGrid(i);
                    yield break;
                }
            }
            yield return null;
        }
    }

    private void Update()
    {
        if (isSpinning)
        {
            MoveSymbols(Time.deltaTime);
        }
    }

    private void MoveSymbols(float deltaTime)
    {
        float bottomLimit = -symbolSpacing * 1.5f;

        for (int i = 0; i < spawnedSymbols.Count; i++)
        {
            Vector3 pos = spawnedSymbols[i].localPosition;
            pos.y -= spinSpeed * deltaTime;

            if (pos.y < bottomLimit)
            {
                pos.y += symbolSpacing * spawnedSymbols.Count;
            }

            spawnedSymbols[i].localPosition = pos;
        }
    }

    private void SnapToGrid(int centerIndex)
    {
        float offset = spawnedSymbols[centerIndex].localPosition.y;
        for (int i = 0; i < spawnedSymbols.Count; i++)
        {
            spawnedSymbols[i].localPosition -= new Vector3(0, offset, 0);
        }
    }
}