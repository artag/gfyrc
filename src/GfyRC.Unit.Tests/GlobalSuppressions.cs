// This file is used by Code Analysis to maintain SuppressMessage
// attributes that are applied to this project.
// Project-level suppressions either have no target or are given
// a specific target and scoped to a namespace, type, member, etc.

using System.Diagnostics.CodeAnalysis;

[assembly: SuppressMessage(
    "Naming",
    "CA1707:Identifiers should not contain underscores",
    Justification = "Underscores in test names are allowed")]

[assembly: SuppressMessage(
    "StyleCop.CSharp.OrderingRules",
    "SA1201:Elements should appear in the correct order",
    Justification = "Order of test elements is insignificant")]

[assembly: SuppressMessage(
    "StyleCop.CSharp.DocumentationRules",
    "SA1611:Element parameters should be documented",
    Justification = "Test parameter documentation is optional")]

[assembly: SuppressMessage(
    "Maintainability",
    "SP2101:Method is too long",
    Justification = "Longer test cases and methods are acceptable")]

[assembly: SuppressMessage(
    "Maintainability",
    "CA1515:Consider making public types internal",
    Justification = "Test classes and methods should be public")]
