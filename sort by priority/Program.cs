using System;
using System.Linq;

// public enum NS
// {
//     n, // 0
//     l, // 1
//     m, // 2
//     h, // 3
//     x  // 4
// }

public class HelloWorld
{
    public static void Main(string[] args)
    {
        // if (track.Length % 2 == 0)
        // {
        //     track = new string(
        //         track
        //             .Select(ch => char.ToLower(ch))
        //             .OrderBy(ch =>
        //             {
        //                 if (Enum.TryParse<NS>(ch.ToString(), out var val))
        //                     return (int)val;

        //                 // ako se pojavi znak koji nije n/l/m/h/x, stavi ga na kraj
        //                 return int.MaxValue;
        //             })
        //             .ToArray()
        //     );
        // } else {
        //     track = new string (
        //         track
        //             .Select(ch => char.ToLower(ch))
        //             .OrderByDescending(ch => {
        //                 if(Enum.TryParse<NS>(ch.ToString(), out var val))
        //                     return (int)val;

        //                 return int.MaxValue;
        //             }).ToArray()
        //         );
        // }
        string track = Console.ReadLine();

        char[] selected = new char[] { 'n', 'l', 'm', 'h', 'x' };

        if (track.Length % 2 == 0)
        {
            track = new string(
                track
                    .Select(ch => char.ToLower(ch))
                    .OrderBy(ch =>
                    {
                        int index = Array.IndexOf(selected, ch);
                        return index == -1 ? int.MaxValue : index;

                    })
                    .ToArray()
            );
        }
        else
        {
            track = new string(
                track
                    .Select(ch => char.ToLower(ch))
                    .OrderByDescending(ch => {
                        int index = Array.IndexOf(selected, ch);
                        return index == -1 ? int.MaxValue : index;
                    }).ToArray()
                );
        }

        Console.WriteLine(track);
    }
}
