public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        Dictionary<int, int> numsDict = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            var num2 = target - nums[i];

            if (numsDict.ContainsKey(num2))
            {
                int[] output = { numsDict[num2], i };
                return output;
            }
            if (!numsDict.ContainsKey(nums[i]))
                numsDict.Add(nums[i], i);
        }
        return null;
    }
}

/* 
OBSERVAÇÕES:
Segunda tentativa, agora pesquisando sobre o hashmap usando dictionary. A lógica é bem simples, mas uma travada na mente embola tudo... Agora faz mais sentido.

RESULTADOS:
AVALIAÇÃO: ACCEPTED
COMPLEXIDADE: TEMPO O(1) - ESPAÇO O(1) 
RUNTIME: 1 ms, BEATS 99,12%
MEMORY: 49,07 MB, BEATS 41,86%
Erros encontrados:
- Verificação da existência da chave antes de adicionar ao dicionário.
*/