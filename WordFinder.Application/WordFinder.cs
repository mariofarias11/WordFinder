using System;
using System.Collections.Generic;
using System.Linq;

namespace WordFinder.Application;

/// <summary>
/// Finds words inside a 2D matrix. 
/// Supports searching horizontally and vertically  
/// </summary>
public class WordFinder
{
    private readonly HashSet<string> _matrixSequences = new();

    /// <summary>
    /// Initializes the word finder with a matrix of equal-length strings.
    /// </summary>
    /// <param name="matrix">Enumerable of strings, each string representing a row in the matrix.</param>
    /// <exception cref="ArgumentException">Thrown if rows are not all the same length.</exception>
    public WordFinder(IEnumerable<string> matrix)
    {
        var rows = matrix.ToList();

        if (rows.Count == 0)
        {
            throw new ArgumentException("Matrix cannot be empty.");
        }

        var rowCount = rows.Count;
        var columnCount = rows.First().Length;

        // Ensure all rows have the same number of columns
        if (rows.Any(r => r.Length != columnCount))
        {
            throw new ArgumentException("All rows in the matrix must have the same length.");
        }

        // Convert each row string into a char[] for easier indexing
        var grid = rows.Select(row => row.ToCharArray()).ToArray();

        // Extract horizontal sequences (each row as a string)
        for (var row = 0; row < rowCount; row++)
        {
            var rowString = new string(grid[row]);
            _matrixSequences.Add(rowString);
        }

        // Extract vertical sequences (each column as a string)
        for (var col = 0; col < columnCount; col++)
        {
            var columnChars = new char[rowCount];
            for (var row = 0; row < rowCount; row++)
            {
                columnChars[row] = grid[row][col];
            }
            
            var columnString = new string(columnChars);
            _matrixSequences.Add(columnString);
        }
    }

    /// <summary>
    /// Finds the top 10 words from the input stream that occur most frequently in the matrix.
    /// A word is considered found if it exists as a substring in any row or column. 
    /// </summary>
    /// <param name="wordStream">Enumerable of words to search for.</param>
    /// <returns>Up to 10 words ordered by descending frequency.</returns>
    public IEnumerable<string> Find(IEnumerable<string> wordStream)
    {
        // Dictionary to store the count of occurrences of each word
        var wordCounts = new Dictionary<string, int>();

        // Make sure we only process each word once
        var uniqueWords = new HashSet<string>(wordStream);

        foreach (var word in uniqueWords)
        {
            var count = 0;

            // Count how many times this word appears in all sequences
            foreach (var sequence in _matrixSequences)
            {
                var index = 0;
                while ((index = sequence.IndexOf(word, index, StringComparison.Ordinal)) != -1)
                {
                    count++;
                    index += 1; // move forward to allow overlapping matches
                }
            }

            if (count > 0)
            {
                wordCounts[word] = count;
            }
        }

        // Return top 10 words ordered by descending count
        return wordCounts
            .OrderByDescending(kvp => kvp.Value)
            .ThenBy(kvp => kvp.Key) // optional: sort alphabetically for tie-breaks
            .Take(10)
            .Select(kvp => kvp.Key);
    }
}