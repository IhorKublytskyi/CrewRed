## Total count
111
## Assumptions
For optimized processing of large data files, I would definitely 
use some of the specialized libraries for working with
CSV files. But if we're talking about a pure C# implementation,
I would use `ReadOnlySpan<T>` instead of `Split()` in `TaxiDataParser` to avoid memory allocation and reduce the load on the GC. 
I would also use `System.Threading.Channels` in my implementation to read the file and write it to the database concurrently.
