using System;
using WordFinder.Application;

// Define the word stream
var wordStream = TestCases.WordStream;
var matrix = TestCases.Matrix;

// Instantiate the WordFinder
var wordFinder = new WordFinder.Application.WordFinder(matrix);

// Find the top 10 words
var result = wordFinder.Find(wordStream);

// Output the results
Console.WriteLine("Words found in the matrix:");
foreach (var word in result)
{
    Console.WriteLine(word);
}