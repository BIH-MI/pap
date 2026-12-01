# Mapping snapshot tests

The tests in this folder record what each mapping (domain model ⇄ view model, import payload → domain model) produces
for a set of inputs, and compare every later run against that record. They were introduced before the migration from
AutoMapper to Mapperly to prove that the new mappers behave like the old ones, and they keep guarding the mappers
since.

## Files

| File | Purpose |
|---|---|
| `IMappingUnderTest.cs` | Every mapping operation of PAPWeb, called the way controllers and services call it. |
| `MapperlyUnderTest.cs` | The implementation of `IMappingUnderTest` with the mappers in `PAPWeb/Models/Mappers`. |
| `MappingCatalogue.cs` | The cases: one entry per mapping with its inputs. |
| `ObjectFiller.cs` | Generates the inputs deterministically. |
| `SnapshotWriter.cs` | Writes a result as readable text, member by member. |
| `SnapshotAssert.cs` | Compares the text with the stored snapshot, or (re)writes it. |
| `MappingTestServices.cs` | The services some mappers need (tenants, localisation, hashing), with an in-memory database. |
| `MapperlySnapshotTests.cs` | The xUnit test: one test per catalogue case. |
| `Snapshots/*.txt` | The approved results, one file per case (e.g. `Project.Index.txt`, `Committee.Details.txt`). |

The FDPG import of the worker has the same kind of tests in `PAPWorkerTest/Mapping` (`FdpgMappingSnapshotTests.cs`,
snapshots in `PAPWorkerTest/Mapping/Snapshots`).

## How a snapshot is produced

For every case the catalogue runs the mapping with

- three fully populated inputs with fixed seeds (`Full 1`, `Full 2`, `Full 3`),
- one sparse input with null references and empty lists (`Sparse 1`),
- and, where it matters, targeted extra inputs, e.g. the "other centre" option, duplicate keys in select lists, a
  status given as display name, or a new data request without status.

`ObjectFiller` derives every value from the seed, so the inputs are the same in every run. `SnapshotWriter` writes the
result as text: each section starts with `## <input>`, followed by the members of the result sorted by name (ordinal).
If the mapping throws, the section contains `<throws ExceptionType>` instead; the innermost exception type is
recorded.

## How the test checks

`MapperlySnapshotTests` runs each case and compares the text with `Snapshots/<case>.txt`. Any difference fails the
test, so an unintended change of a mapping (a member that stays empty, a different text, a new exception) is noticed.
A missing snapshot file also fails the test.

## Changing a mapping on purpose

1. Change the mapper.
2. Rewrite the snapshots:

   ```powershell
   $env:PAP_UPDATE_SNAPSHOTS = "1"; dotnet test PAPWebTest --filter "FullyQualifiedName~MapperlySnapshot"; Remove-Item Env:PAP_UPDATE_SNAPSHOTS
   ```

3. Review the difference with `git diff -- PAPWebTest/Mapping/Snapshots` and check that it contains exactly the
   intended change, nothing else.
4. Commit the snapshots together with the mapper change.

For the worker use `PAPWorkerTest` and the filter `FullyQualifiedName~FdpgMapperSnapshot`.

## Adding a mapping

1. Add the operation to `IMappingUnderTest` and implement it in `MapperlyUnderTest`, calling the mapper like the
   application does.
2. Add a case to `MappingCatalogue` (`Each<TSource>(...)`). Use `prepare` to turn generated values into realistic ones
   (e.g. valid status names) and `extras` for inputs the generated ones do not cover.
3. Create the snapshot with `PAP_UPDATE_SNAPSHOTS=1` and review the new file.

## Limits

The snapshots only cover the inputs in the catalogue. A case that is not there is not checked: the crash when saving a
new data request (a form without status) was not noticed because no input had an empty status; that input was added
afterwards. When a mapping fails in the application, add the failing input as an extra case.
