namespace Day2;

class Program
{
    private const string Sequence = "roygbvroygbv";
    private const string RearrangedSequence = "rvbgyo";

    // private const string RobotProgram = "roygbvroygbvroygbv";

    private const string RobotProgram =
        "orbvbrvbovbrbvrbbvgbrroogroogbvrgrvgvbvobboovbobbogbgrrvrgrvbogvgbgvbobvrobrvggbrvvbovbvbvvrvovvgrvrgrgoovvgrogbvogvgbbvovgggrvgvgggogovvgoorvgovvvvgrvbgggorbgogbovovvggvgorvvvorbrbrrbbgogggboroggrrgbvrrrbovvrvggvbovgrrrvvovgoovvobovggrrvbvobbvrvggvbovbvgogbrrorogrbrvvgrvgoborbbroogogovvovvoogovbrrovvbobrvgvooovgvvobrovgvgvvbvgvbrbvvbrorvogbbrrgbbbgrbbgvggobrvbbboggororvvgbobvvoogbrgrogrrrvorvgborvbobvvrbbbrgbbrbvbvgbvvvggorvgrvrbgorogrvvrbvvogbobggvgvgrvggoogggvgvvrvbgvvgbvovvrbbrvggbbvvgbgbgoorgobbvbobrorvobvovvvrrgovrgvvbgggrrrggbgrgrrggvorvgvovobrgbvgrgggbvvogbgoovbgbgrbgvgrvbvrvvovvrvoborovvrrbvvgobbrborvogrvbbrgbrbrbrbbbgbbovvrbvgvvobgboogrrgvogrvoorvobgroovrrgrobvvgovbvovggrovovgvvbggrvrrgvgbbrvrbvrogbrgbvoovvbovovbrvrrororvvbbvrvbgvvgobbgvovvbvbogvvrrrvbbvvgvbrgborgrvrboovvgbvbrvbrvorrrorrrvvobovbobobrbbbgbgvgggbrgvrrvggrogvbgvbrrvbrbobrrvrgogooggovovvrrrobvgrgooggvgogrrooovgrovgvrbgvogovgvogorobogvgrrogbgvgovbvbbvbgbbvvgoovvvgrgvgbvoborrorvbbvbvgbvvogboogogvobgggroogro";


    static void Main(string[] args)
    {
        var currentPos = 'r';
        var distanceTravelled = 0;

        //Part 1
        foreach (var color in RobotProgram)
        {
            distanceTravelled += Move(currentPos, color);
            currentPos = color;
        }

        Console.WriteLine($"Normal distance travelled: {distanceTravelled}");

        //Part 2
        currentPos = 'r';
        distanceTravelled = 0;

        var rearrangedProgram = RearrangeProgram(RobotProgram);

        foreach (var color in rearrangedProgram)
        {
            distanceTravelled += Move(currentPos, color);
            currentPos = color;
        }

        Console.WriteLine($"Rearranged distance travelled: {distanceTravelled}");
    }


    private static int Move(char start, char color)
    {
        var firstPos = 0;
        var secondPos = 0;


        for (var i = 0; i < Sequence.Length; i++)
        {
            if (Sequence[i] == start)
            {
                firstPos = i;
                break;
            }
        }

        for (var i = firstPos + 1; i < Sequence.Length; i++)
        {
            if (Sequence[i] == color)
            {
                secondPos = i;
                break;
            }
        }

        return secondPos - firstPos;
    }

    private static string RearrangeProgram(string program)
    {
        var rearrangedProgram = "";
        var letterCounts = new Dictionary<char, int>();

        foreach (char letter in RobotProgram)
        {
            letterCounts.TryGetValue(letter, out var count);
            letterCounts[letter] = count + 1;
        }

        for (int i = 0; i < RearrangedSequence.Length; i++)
        {
            var currentChar = RearrangedSequence[i];
            var charCount = letterCounts.GetValueOrDefault(currentChar, 0);

            for (int j = 0; j < charCount; j++)
            {
                rearrangedProgram += currentChar;
            }
        }

        return rearrangedProgram;
    }
}