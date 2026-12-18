# EngineQuery Playground coverage

Scope is limited to query examples from [the console Playground](TinyBlueWhale.EngineQuery.Playground/Program.cs). Sales and Labs exercises are excluded. Repeated command shapes, version probes and service registration or mapping checks without a distinct tutorial are not separate lessons. This is a curated subset of the validators, not a count of console assertions.

## Run and reproduce

- Run `dotnet run --project TinyBlueWhale.EngineQuery.Samples -c Release -f net10.0 --no-launch-profile -- --urls http://127.0.0.1:5196`. Open [Basic Select](http://127.0.0.1:5196/#BasicSelect). The default needs no database. Switch to Full implementation for the validator, builder factory, metadata and comparison code.
- [Catalog](TinyBlueWhale.EngineQuery.Samples/Portal/Catalog.cs) names each allowed validator method. [Dispatch](TinyBlueWhale.EngineQuery.Samples/Portal/ProfileDispatch.cs) invokes linked Playground source, including provider-specific methods. The query pane shows the compiled method with indentation normalized. Handwritten SQL and SqlKata have separate methods in each lesson. The adapter adds RECURSIVE outside SQL Server for Tree. Hybrid means the SqlKata example needs raw fragments or adapter SQL.
- For live reads only, provision an **isolated, disposable database** using the matching [scripts](TinyBlueWhale.EngineQuery.Samples/Database). Review create-database.sql first, select the target database, run schema.sql then seed.sql once. **Schema scripts drop tables.** Never point setup at an existing application database. The portal does not initialize databases. Set ENGINEQUERY_DEMO_SQLSERVER, ENGINEQUERY_DEMO_POSTGRESQL or ENGINEQUERY_DEMO_MYSQL to a read-only connection before starting the host.
- The fixture adds users, archived_users, orders, order_items, attribute_users and system_logs beside the original sales data. Categories support the hierarchy. Fixtures include missing matches, null and duplicate emails, overlapping sets, filter boundaries, multiple pages and window partitions. LogicalExpression and WhereComputedExpression correctly produce zero rows because the predicates conflict.
- [Recorded results](TinyBlueWhale.EngineQuery.Samples/Portal/RecordedResults.json) contain one shared EngineQuery rowset per verified case. SQL Server LocalDB 15 executed all three variants via Dapper in a serializable transaction per case. Equality checks ordinal column names ignoring case, normalized numeric values, nulls and duplicate multiplicity. Selected cases also check order. This does not prove identical data types, plans or behavior on other data. Saved results require matching script, SQL and parameter fingerprints. No timings are replayed.
- To refresh from the isolated SQL Server fixture, use the local-only `--record-local` CLI from the repository root with the allowed LocalDB instance and EngineQuerySample configured in ENGINEQUERY_DEMO_SQLSERVER. Rebuild to embed results. No HTTP recording route. Verify the fixture was reset before recording. EngineQuery construction timing includes reflection, setup and Build(). Treat timings as diagnostic only.

## Evidence

Release build verified with warnings treated as errors. NUnit passed 298 tests per framework (net8.0 and net10.0). Run the Samples DLL with `--check` for generation checks and `node --test TinyBlueWhale.EngineQuery.Samples/Portal/http.test.mjs` against the host above for source, preview, recordings, input and execution guard tests.

All 98 lessons display C# for EngineQuery, handwritten SQL and SqlKata on SqlServer2012, PostgreSql93 and MySql8031. HTTP tests cover all 294 combinations. All generate SQL and binding lists except the four intentional EngineQuery rejections. The other two implementations show the mismatched projections for inspection. DML is generation only. SQL Server matched 77 reads plus ConditionalOr with the email predicate disabled (one row). PostgreSQL and MySQL scripts and live equivalence are unverified. Inspect identity retrieval, lateral syntax, null ordering, collation and quoted aliases on those servers before claiming parity.

|Lesson and comparison source|Playground validator and method (SQL Server)|SqlKata|SQL Server execution / equality|
|---|---|---|---|
|[AggregateComputedExpression](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AggregateComputedExpressionLesson.cs)|AggregateComputedExpressionQueryValidator.BuildQuery|Hybrid|Matched · 10 rows|
|[BasicGroupedAggregate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/BasicGroupedAggregateLesson.cs)|AggregateGroupingStructuralQueryValidator.BuildBasicGroupedAggregateQuery|Builder|Matched · 10 rows|
|[MultipleGroupSources](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultipleGroupSourcesLesson.cs)|AggregateGroupingStructuralQueryValidator.BuildMultipleGroupSourcesQuery|Builder|Matched · 10 rows|
|[MultipleAggregates](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultipleAggregatesLesson.cs)|AggregateGroupingStructuralQueryValidator.BuildMultipleAggregatesQuery|Builder|Matched · 10 rows|
|[SameTypeGroupedSources](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SameTypeGroupedSourcesLesson.cs)|AggregateGroupingStructuralQueryValidator.BuildSameTypeGroupedSourcesQuery|Hybrid|Matched · 3 rows|
|[Aggregate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AggregateLesson.cs)|AggregateQueryValidator.BuildQuery|Builder|Matched · 10 rows|
|[GroupBy](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/GroupByLesson.cs)|GroupByQueryValidator.BuildQuery|Builder|Matched · 10 rows|
|[Having](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/HavingLesson.cs)|HavingQueryValidator.BuildQuery|Hybrid|Matched · 2 rows|
|[TableAlias](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/TableAliasLesson.cs)|TableAliasQueryValidator.BuildQuery|Builder|Matched · 29 rows|
|[CommonTableExpression](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CommonTableExpressionLesson.cs)|CommonTableExpressionQueryValidator.BuildSqlServerQuery|Builder|Matched · 5 rows|
|[Tree](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/TreeLesson.cs)|RecursiveCommonTableExpressionQueryValidator.BuildSqlServerQuery|Hybrid|Matched · 4 rows|
|[DependencyInjection](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DependencyInjectionLesson.cs)|DependencyInjectionQueryValidator.BuildQuery|Builder|Matched · 11 rows|
|[CaseWhen](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CaseWhenLesson.cs)|CaseWhenQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[ComputedExpression](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ComputedExpressionLesson.cs)|ComputedExpressionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[LogicalExpression](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/LogicalExpressionLesson.cs)|LogicalExpressionQueryValidator.BuildQuery|Builder|Matched · 0 rows|
|[WhereComputedExpression](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/WhereComputedExpressionLesson.cs)|WhereComputedExpressionQueryValidator.BuildQuery|Hybrid|Matched · 0 rows|
|[InsertCommand](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertCommandLesson.cs)|InsertCommandQueryValidator.BuildInsertValuesQuery|Builder|DML / blocked|
|[InsertIdentity](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertIdentityLesson.cs)|InsertCommandQueryValidator.BuildSqlServerInsertIdentityQuery|Builder|DML / blocked|
|[InsertMultipleValues](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertMultipleValuesLesson.cs)|InsertMultipleValuesQueryValidator.BuildQuery|Builder|DML / blocked|
|[InsertSelect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertSelectLesson.cs)|InsertSelectQueryValidator.BuildInsertSelectQuery|Builder|DML / blocked|
|[InsertSelectWithWhere](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertSelectWithWhereLesson.cs)|InsertSelectQueryValidator.BuildInsertSelectWithWhereQuery|Builder|DML / blocked|
|[InsertSelectWithSameTypeJoin](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InsertSelectWithSameTypeJoinLesson.cs)|InsertSelectQueryValidator.BuildInsertSelectWithSameTypeJoinQuery|Builder|DML / blocked|
|[CrossApply](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CrossApplyLesson.cs)|ApplyLateralJoinQueryValidator.BuildSqlServerCrossApplyQuery|Hybrid|Matched · 10 rows|
|[OuterApply](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/OuterApplyLesson.cs)|ApplyLateralJoinQueryValidator.BuildSqlServerOuterApplyQuery|Hybrid|Matched · 32 rows|
|[LateralComposition](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/LateralCompositionLesson.cs)|ApplyLateralJoinQueryValidator.BuildSqlServerLateralCompositionQuery|Hybrid|Matched · 7 rows|
|[JoinProjection](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/JoinProjectionLesson.cs)|JoinProjectionQueryValidator.BuildQuery|Builder|Matched · 20 rows|
|[Join](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/JoinLesson.cs)|JoinQueryValidator.BuildQuery|Builder|Matched · 20 rows|
|[MultiSourceComputedWhere](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiSourceComputedWhereLesson.cs)|MultiSourceComputedWhereQueryValidator.BuildQuery|Builder|Matched · 13 rows|
|[MultiSourceOrderBy](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiSourceOrderByLesson.cs)|MultiSourceOrderByQueryValidator.BuildQuery|Builder|Matched · 20 rows|
|[MultiSourceWhereIf](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiSourceWhereIfLesson.cs)|MultiSourceWhereIfQueryValidator.BuildQuery|Builder|Matched · 12 rows|
|[MultiSourceWhere](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiSourceWhereLesson.cs)|MultiSourceWhereQueryValidator.BuildQuery|Builder|Matched · 9 rows|
|[AliasMatched](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AliasMatchedLesson.cs)|SelfJoinQueryValidator.BuildAliasMatchedQuery|Builder|Matched · 4 rows|
|[SequentialProjection](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SequentialProjectionLesson.cs)|SelfJoinQueryValidator.BuildSequentialProjectionQuery|Builder|Matched · 4 rows|
|[JoinedSourceOrdering](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/JoinedSourceOrderingLesson.cs)|SelfJoinQueryValidator.BuildJoinedSourceOrderingQuery|Builder|Matched · 4 rows|
|[MultipleSameTypeJoin](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultipleSameTypeJoinLesson.cs)|SelfJoinQueryValidator.BuildMultipleSameTypeJoinQuery|Builder|Matched · 4 rows|
|[AttributeSelect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AttributeSelectLesson.cs)|AttributeMetadataQueryValidator.BuildSelectQuery|Builder|Matched · 2 rows|
|[AttributeInsert](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AttributeInsertLesson.cs)|AttributeMetadataQueryValidator.BuildInsertQuery|Builder|DML / blocked|
|[AttributeUpdate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AttributeUpdateLesson.cs)|AttributeMetadataQueryValidator.BuildUpdateQuery|Builder|DML / blocked|
|[AttributeDelete](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AttributeDeleteLesson.cs)|AttributeMetadataQueryValidator.BuildDeleteQuery|Builder|DML / blocked|
|[FluentSelect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/FluentSelectLesson.cs)|FluentMetadataQueryValidator.BuildSelectQuery|Builder|Matched · 29 rows|
|[FluentInsert](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/FluentInsertLesson.cs)|FluentMetadataQueryValidator.BuildInsertQuery|Builder|DML / blocked|
|[FluentUpdate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/FluentUpdateLesson.cs)|FluentMetadataQueryValidator.BuildUpdateQuery|Builder|DML / blocked|
|[FluentDelete](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/FluentDeleteLesson.cs)|FluentMetadataQueryValidator.BuildDeleteQuery|Builder|DML / blocked|
|[Ascending](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/AscendingLesson.cs)|OrderingQueryValidator.BuildAscendingQuery|Builder|Matched · 32 rows|
|[Descending](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DescendingLesson.cs)|OrderingQueryValidator.BuildDescendingQuery|Builder|Matched · 32 rows|
|[ThenBy](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ThenByLesson.cs)|OrderingQueryValidator.BuildThenByQuery|Builder|Matched · 32 rows|
|[MixedDirection](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MixedDirectionLesson.cs)|OrderingQueryValidator.BuildMixedDirectionQuery|Builder|Matched · 32 rows|
|[DynamicOrderingPagination](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DynamicOrderingPaginationLesson.cs)|DynamicOrderingPaginationQueryValidator.BuildQuery|Builder|Matched · 10 rows|
|[TakeOnly](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/TakeOnlyLesson.cs)|PaginationQueryValidator.BuildTakeOnlyQuery|Builder|Matched · 10 rows|
|[SkipOnly](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SkipOnlyLesson.cs)|PaginationQueryValidator.BuildSkipOnlyQuery|Builder|Matched · 12 rows|
|[SkipAndTake](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SkipAndTakeLesson.cs)|PaginationQueryValidator.BuildSkipAndTakeQuery|Builder|Matched · 10 rows|
|[WhereCollection](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/WhereCollectionLesson.cs)|WhereCollectionQueryValidator.BuildSelectQuery|Builder|Matched · 1 rows|
|[CollectionInsert](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CollectionInsertLesson.cs)|WhereCollectionQueryValidator.BuildInsertSelectQuery|Builder|DML / blocked|
|[CollectionUpdate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CollectionUpdateLesson.cs)|WhereCollectionQueryValidator.BuildUpdateQuery|Builder|DML / blocked|
|[CollectionDelete](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CollectionDeleteLesson.cs)|WhereCollectionQueryValidator.BuildDeleteQuery|Builder|DML / blocked|
|[MultipleOrGroups](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultipleOrGroupsLesson.cs)|WhereLogicalOperatorQueryValidator.BuildMultipleOrGroupsQuery|Builder|Matched · 3 rows|
|[TrailingOr](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/TrailingOrLesson.cs)|WhereLogicalOperatorQueryValidator.BuildTrailingOrQuery|Builder|Matched · 1 rows|
|[SingleOr](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SingleOrLesson.cs)|WhereLogicalOperatorQueryValidator.BuildSingleOrQuery|Builder|Matched · 2 rows|
|[OrThenAnd](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/OrThenAndLesson.cs)|WhereLogicalOperatorQueryValidator.BuildOrThenAndQuery|Builder|Matched · 2 rows|
|[DefaultAnd](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DefaultAndLesson.cs)|WhereLogicalOperatorQueryValidator.BuildDefaultAndQuery|Builder|Matched · 31 rows|
|[ExplicitOr](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ExplicitOrLesson.cs)|WhereLogicalOperatorQueryValidator.BuildExplicitOrQuery|Builder|Matched · 2 rows|
|[ConsecutiveOr](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ConsecutiveOrLesson.cs)|WhereLogicalOperatorQueryValidator.BuildConsecutiveOrQuery|Builder|Matched · 3 rows|
|[OrBlockFollowedByAnd](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/OrBlockFollowedByAndLesson.cs)|WhereLogicalOperatorQueryValidator.BuildOrBlockFollowedByAndQuery|Builder|Matched · 2 rows|
|[ConditionalOr](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ConditionalOrLesson.cs)|WhereLogicalOperatorQueryValidator.BuildConditionalOrQuery|Builder|Matched · 2 rows|
|[WhereStringContains](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/WhereStringContainsLesson.cs)|WhereStringContainsQueryValidator.BuildQuery|Builder|Matched · 2 rows|
|[MultiArgumentScalarFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiArgumentScalarFunctionLesson.cs)|MultiArgumentScalarFunctionQueryValidator.BuildQuery|Hybrid|Matched · 32 rows|
|[ScalarFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ScalarFunctionLesson.cs)|ScalarFunctionQueryValidator.BuildQuery|Hybrid|Matched · 32 rows|
|[WhereScalarFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/WhereScalarFunctionLesson.cs)|WhereScalarFunctionQueryValidator.BuildQuery|Hybrid|Matched · 1 rows|
|[BasicSelect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/BasicSelectLesson.cs)|BasicSelectQueryValidator.BuildQuery|Builder|Matched · 32 rows|
|[ComputedSelect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ComputedSelectLesson.cs)|ComputedSelectQueryValidator.BuildComputedSelectQuery|Hybrid|Matched · 18 rows|
|[Distinct](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DistinctLesson.cs)|DistinctQueryValidator.BuildDistinctCompositionQuery|Builder|Matched · 28 rows|
|[Intersect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/IntersectLesson.cs)|IntersectExceptQueryValidator.BuildIntersectQuery|Builder|Matched · 2 rows|
|[Except](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ExceptLesson.cs)|IntersectExceptQueryValidator.BuildExceptQuery|Builder|Matched · 20 rows|
|[IntersectMismatch](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/IntersectMismatchLesson.cs)|IntersectExceptQueryValidator.BuildIntersectMismatchQuery|Builder|Rejected / blocked|
|[ExceptMismatch](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ExceptMismatchLesson.cs)|IntersectExceptQueryValidator.BuildExceptMismatchQuery|Builder|Rejected / blocked|
|[UnionAll](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/UnionAllLesson.cs)|UnionAllQueryValidator.BuildQuery|Builder|Matched · 25 rows|
|[UnionAllMismatch](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/UnionAllMismatchLesson.cs)|UnionAllQueryValidator.BuildMismatchQuery|Builder|Rejected / blocked|
|[Union](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/UnionLesson.cs)|UnionQueryValidator.BuildQuery|Builder|Matched · 24 rows|
|[UnionMismatch](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/UnionMismatchLesson.cs)|UnionQueryValidator.BuildMismatchQuery|Builder|Rejected / blocked|
|[MultiProvider](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/MultiProviderLesson.cs)|MultiProviderQueryValidator.BuildQuery|Builder|Matched · 2 rows|
|[ProfileIntersect](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ProfileIntersectLesson.cs)|ProviderProfileCapabilityValidator.BuildIntersect|Builder|Matched · 3 rows|
|[ProfileExcept](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ProfileExceptLesson.cs)|ProviderProfileCapabilityValidator.BuildExcept|Builder|Matched · 28 rows|
|[ProfileCte](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ProfileCteLesson.cs)|ProviderProfileCapabilityValidator.BuildSqlServer2012Cte|Builder|Matched · 18 rows|
|[RootSource](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/RootSourceLesson.cs)|StructuralIrQueryValidator.BuildRootSourceQuery|Builder|Matched · 4 rows|
|[SameTypeSources](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SameTypeSourcesLesson.cs)|StructuralIrQueryValidator.BuildSameTypeSourcesQuery|Builder|Matched · 4 rows|
|[SourceReferences](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/SourceReferencesLesson.cs)|StructuralIrQueryValidator.BuildSourceReferencesQuery|Builder|Matched · 4 rows|
|[StructuralInsert](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/StructuralInsertLesson.cs)|StructuralIrQueryValidator.BuildInsertValuesQuery|Builder|DML / blocked|
|[StructuralUpdate](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/StructuralUpdateLesson.cs)|StructuralIrQueryValidator.BuildUpdateQuery|Builder|DML / blocked|
|[CorrelatedExists](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/CorrelatedExistsLesson.cs)|CorrelatedExistsQueryValidator.BuildQuery|Builder|Matched · 6 rows|
|[DerivedTable](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/DerivedTableLesson.cs)|DerivedTableQueryValidator.BuildQuery|Builder|Matched · 5 rows|
|[Exists](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/ExistsLesson.cs)|ExistsQueryValidator.BuildQuery|Builder|Matched · 32 rows|
|[InSubquery](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/InSubqueryLesson.cs)|InSubqueryQueryValidator.BuildQuery|Builder|Matched · 6 rows|
|[NotExists](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/NotExistsLesson.cs)|NotExistsQueryValidator.BuildQuery|Builder|Matched · 26 rows|
|[FirstLastValueWindowFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/FirstLastValueWindowFunctionLesson.cs)|FirstLastValueWindowFunctionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[LagLeadWindowFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/LagLeadWindowFunctionLesson.cs)|LagLeadWindowFunctionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[NtileWindowFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/NtileWindowFunctionLesson.cs)|NtileWindowFunctionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[RankingWindowFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/RankingWindowFunctionLesson.cs)|RankingWindowFunctionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|
|[RowNumberWindowFunction](TinyBlueWhale.EngineQuery.Samples/Portal/Lessons/RowNumberWindowFunctionLesson.cs)|RowNumberWindowFunctionQueryValidator.BuildQuery|Hybrid|Matched · 18 rows|

## Audit cross-reference

IDs follow [the technical audit](EngineQuery_V2_Audit.md). Entries are representative links or limitations. Indirect use does not imply an independent comparison.

|Feature|Playground coverage|
|---|---|
|F01|BasicSelect RootSource|
|F02|Distinct|
|F03|TableAlias MultipleSameTypeJoin|
|F04|Join JoinProjection|
|F05|TableAlias Tree|
|F06|DefaultAnd ExplicitOr MultipleOrGroups|
|F07|WhereStringContains|
|F08|ConditionalOr MultiSourceWhereIf|
|F09|WhereCollection|
|F10|MultiSourceWhere MultiSourceOrderBy|
|F11|ComputedSelect WhereComputedExpression|
|F12|CaseWhen|
|F13|ScalarFunction|
|F14|MultiArgumentScalarFunction|
|F15|WhereScalarFunction|
|F16|GroupBy|
|F17|Aggregate|
|F18|AggregateComputedExpression|
|F19|Having|
|F20|MixedDirection|
|F21|SkipAndTake DynamicOrderingPagination|
|F22|Exists CorrelatedExists NotExists|
|F23|InSubquery|
|F24|DerivedTable|
|F25|CommonTableExpression|
|F26|Tree|
|F27|CrossApply OuterApply|
|F28|UnionAll|
|F29|Union|
|F30|Intersect Except|
|F31|RankingWindowFunction RowNumberWindowFunction|
|F32|LagLeadWindowFunction|
|F33|FirstLastValueWindowFunction|
|F34|NtileWindowFunction|
|F35|InsertCommand InsertMultipleValues|
|F36|InsertIdentity|
|F37|InsertSelect CollectionInsert|
|F38|FluentUpdate CollectionUpdate|
|F39|FluentDelete CollectionDelete|
|F40|All valid examples|
|F41|Having ConditionalOr|
|F42|Indirect only, no standalone rewrite lesson|
|F43|FluentSelect MultiProvider|
|F44|AttributeSelect|
|F45|No standalone convention lesson|
|F46|No standalone EF lesson|
|F47|DependencyInjection|
|F48|No separate factory lesson|
|F49|Three profile choices|
|F50|Indirect dialect quoting only|
|F51|Typed DI and extensions used indirectly|
|F52|No custom compiler lesson|
|F53|Portal uses Dapper directly|
|F54|External Dapper reader|
|F55|External Dapper async and cancellation|
|F56|External read transaction|
|F57|Outside Playground|
