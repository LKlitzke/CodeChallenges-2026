public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    int[] output = { i, j };
                    return output;
                }
                else continue;
            }
        }
        return null;
    }
}

/* 
OBSERVAÇÕES:
Primeira tentativa ao iniciar os desafios de código no LeetCode. Não lembro de cabeça como resolve por meio de Hashmap, contudo a forma mais tradicional via loops aninhados é simples e fácil e implementar.

RESULTADOS:
AVALIAÇÃO: ACCEPTED
COMPLEXIDADE: TEMPO O(n^2) - ESPAÇO O(1) 
RUNTIME: 29 ms, BEATS 43,13%
MEMORY: 48,00 MB, BEATS 99,46%
Erros encontrados:
- Criação de array com dados iniciais
- Retorno null caso não haja solução

*/