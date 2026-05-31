

// =====================================================================
// Looping_Lab_C_SynthesisAndDebug.cs
// ======================================================
// Lab C: Loops — Synthesis & Debugging (Paper → Code)
//
// GOAL
//   For each task: (1) write a precise pre/post condition; (2) write the loop(s);
//   (3) verify with BEFORE / INSIDE / AFTER with tuple checks; (4) debug/fix when requested.
//
//
//
using System;

class Program_C
{
    static void Main()
    {
        // PROMPT — EX 1: Digit sum of a non‑negative integer (e.g., n = 572)
        // Compute the sum of decimal digits by repeatedly taking % 10 and / 10 until no digits remain.
        // Author a precise pre/post before coding.
        //   • Suggested Columns: (n1, digitSum, temp)
        //   • Pre: n1 ≥ 0, digitSum = 0, temp = n1
        //   • Post: digitSum equals the sum of digits of n1 and temp = 0
        // Checkpoints: BEFORE/INSIDE (first K = 3 rows at loop top)/AFTER.
        //
        // EX 1 — Digit sum
        int n1 = 572;
        int digitSum = 0;
        int temp = n1;
        int iter1 = 0;

        // BEFORE — (n1, digitSum, temp)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO: temp has digits left */ )
        {
            iter1++;
            if (iter1 <= 3)
            {
                /* INSIDE — (n1, digitSum, temp) */
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            // TODO — add (temp % 10) to digitSum; temp /= 10
        }

        // AFTER — (n1, digitSum, temp)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 2: Integer power — a^b for b ≥ 0 (e.g., a = 3, b = 4)
        // Multiply a by itself b times using a loop counter that counts down.
        // Author pre/post, then implement.
        //   • Columns: (bb, pow)
        //   • Pre: pow = 1, bb = b ≥ 0
        //   • Post: pow = a^b and bb = 0
        // Checkpoints: BEFORE/INSIDE (K = 3)/AFTER.
        //
        // EX 2 — Integer power
        int a = 3;
        int b = 4;
        int pow = 1;
        int iter2 = 0;
        int bb = b;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO: bb has multiplications left */ )
        {
            iter2++;
            if (iter2 <= 3)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            // TODO — multiply; decrement bb
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 3: GCD by Euclid (modulo form)
        // Repeatedly set (x, y) = (y, x % y) until y == 0; the result is x.
        // Author pre/post, then implement.
        //   • Columns: (x, y)
        //   • Pre: x > 0, y ≥ 0
        //   • Post: y = 0 and x = gcd(x0, y0)
        // Checkpoints: BEFORE/INSIDE (K = 3)/AFTER.
        //
        // EX 3 — GCD (Euclid)
        int x = 64;
        int y = 36;
        int iter3 = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO: continue until y==0 */ )
        {
            iter3++;
            if (iter3 <= 3)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            // TODO — (x, y) = (y, x%y)
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 4: Pattern printing — triangle of '*' with n rows (n = 4)
        // For each row r from 1..n, print exactly r stars.
        // Author pre/post for outer and inner loops.
        //   • Outer Columns: (row)
        //   • Inner Columns: (row, col, starsPrinted)
        //   • Post (outer): row = n+1; Post (inner): starsPrinted = row and col = row+1
        // Checkpoints: BEFORE/INSIDE for outer; INSIDE (first K = 2) for inner; AFTER overall.
        //
        // EX 4 — Pattern printing (triangle)
        int row = 1;
        int iter4outer = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO row bounds */ )
        {
            iter4outer++;
            if (iter4outer <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            int col = 1;
            int starsPrinted = 0;
            int iter4inner = 0;
            while ( /* TODO col bounds */ )
            {
                iter4inner++;
                // compute one '*'
                starsPrinted++;
                if (iter4inner <= 2)
                {
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine();
                }
                Console.Write("*");
                // TODO — advance col
                col++;
            }
            Console.WriteLine();
            // TODO — advance row
            row++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 5: n×n multiplication table (n = 3)
        // Print a multiplication grid where cell (r, c) equals r * c.
        // Author pre/post for both loops and verify with tuples.
        //   • Outer Columns: (r)
        //   • Inner Columns: (r, c, prod)
        //   • Post (outer): r = n+1; Post (inner): c = n+1 for each row
        // Checkpoints: BEFORE/INSIDE for outer; INSIDE (first K = 2) for inner; AFTER overall.
        //
        // EX 5 — Multiplication table
        int n = 3;
        int r = 1;
        int iter5outer = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO r<=n */ )
        {
            iter5outer++;
            if (iter5outer <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            int c = 1;
            int iter5inner = 0;
            while ( /* TODO c<=n */ )
            {
                int prod = r * c;
                iter5inner++;
                if (iter5inner <= 2)
                {
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine();
                }
                Console.Write($"{prod,4}");
                // TODO — advance c
                c++;
            }
            Console.WriteLine();
            // TODO — advance r
            r++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 6: Read numbers until 0; print factors for each positive; stop if > 100
        // Assume numeric input. At the END of each iteration, read the next integer with int.Parse.
        // For each positive number ≤ 100, print all of its factors using an inner loop;
        // skip negatives; stop on 0 or any input > 100.
        // Author your own precise pre/post before coding.
        //   • Columns: (current)
        // Checkpoints: BEFORE/INSIDE (K = 2)/AFTER.
        //
        // EX 6 — Factors with sentinel and cap
        int current = 12;
        int iter6 = 0; // seed example; replace with interactive input when testing

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO: stop when current==0 OR current>100 */ )
        {
            iter6++;
            if (iter6 <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            if (current > 0 && current <= 100)
            {
                // print factors using an inner loop d=1..current
                int d = 1;
                while (d <= current)
                {
                    if (current % d == 0) Console.Write($"{d} ");
                    d++;
                }
                Console.WriteLine();
            }
            // END of loop: read next
            // current = int.Parse(Console.ReadLine());
            current = 0; // placeholder for non‑interactive run
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 7: Debug — Off‑by‑one
        // The intent is to print 1,2,3,4,5 exactly once. Fix initialization/condition/update to meet the spec.
        // Author pre/post, then make the smallest change that satisfies the post.
        // Columns: (d1)
        //
        // EX 7 — Debug Off‑by‑one
        int d1 = 0;
        int iter7 = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while (d1 < 5) // TODO: adjust init/condition/update
        {
            iter7++;
            if (iter7 <= 3)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            Console.WriteLine(d1);
            d1++; // TODO maybe move or change
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 8: Debug — Infinite loop (missing/incorrect update)
        // Make the loop terminate after printing exactly 1..4.
        // Columns: (d2)
        //
        // EX 8 — Debug Infinite
        int d2 = 1;
        int iter8 = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while (d2 <= 4)
        {
            iter8++;
            if (iter8 <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            Console.WriteLine(d2);
            // TODO — ensure progress toward termination
            d2++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 9: Debug — Branch‑skewed update
        // Ensure the counter updates every iteration regardless of branch so the loop terminates correctly.
        // Columns: (d3)
        //
        // EX 9 — Debug Branch‑skewed update
        int d3 = 1;
        int iter9 = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while (d3 <= 5)
        {
            iter9++;
            if (iter9 <= 3)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            if (d3 % 2 == 0)
            {
                Console.WriteLine($"Even: {d3}");
            }
            else
            {
                Console.WriteLine($"Odd: {d3}");
                // BUG: update only here
            }
            // TODO — place a single update that always executes
            d3++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 10: Equivalence — while ↔ for with same postcondition
        // Compute the same sum 1..5 twice: once with while, once with for.
        // Prove via tuple checks that the final state matches.
        // Columns: (wi, wsum) for while; (fsum) for for; compare wsum vs fsum after both loops.
        //
        // EX 10 — Equivalence (while vs for)
        int wi = 1;
        int wsum = 0;
        int iter10a = 0;

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while (wi <= 5)
        {
            iter10a++;
            if (iter10a <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            wsum += wi;
            wi++;
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        int fsum = 0;
        int iter10b = 0;

        // BEFORE for — (fsum)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        for (int fi = 1; fi <= 5; fi++)
        {
            iter10b++;
            if (iter10b <= 2)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            fsum += fi;
        }

        // AFTER — compare (wsum) and (fsum)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        // PROMPT — EX 11: Design choice — minimal t with 1+2+...+t ≥ n
        // Choose a loop pattern (accumulation or search framing) to compute the smallest t
        // such that the running triangular sum reaches or exceeds n.
        // Author pre/post, implement, and verify.
        // Columns: (t, partial)
        //
        // EX 11 — Minimal t for triangular sum
        int need = 8;
        int t = 0;
        int partial = 0;
        int iter11 = 0;

        // BEFORE — (t, partial)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        while ( /* TODO: condition */ )
        {
            iter11++;
            if (iter11 <= 3)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
            }
            // TODO — update t, partial
        }

        // AFTER — (t, partial)
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
    }
}
