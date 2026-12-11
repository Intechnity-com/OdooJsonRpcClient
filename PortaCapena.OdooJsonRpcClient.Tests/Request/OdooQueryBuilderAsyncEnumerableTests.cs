using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Result;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;
using PortaCapena.OdooJsonRpcClient.Tests.Infrastructure;
using Xunit;

namespace PortaCapena.OdooJsonRpcClient.Tests.Request
{
    public class OdooQueryBuilderAsyncEnumerableTests
    {
        private readonly FakeOdooServer _server = new FakeOdooServer();

        /// <summary>Fake search_read over records with ids 1..count: supports "id &gt;" condition, offset and limit.</summary>
        private OdooRepository<TestPartnerOdooModel> CreateRepository(int count)
        {
            _server.OnObjectCall = r =>
            {
                var afterId = r.ModelArgs[0].Where(x => x.Type == Newtonsoft.Json.Linq.JTokenType.Array && (string)x[0] == "id" && (string)x[1] == ">").Select(x => (long)x[2]).DefaultIfEmpty(0).Max();
                var offset = (int?)r.Kwargs?["offset"] ?? 0;
                var limit = (int?)r.Kwargs?["limit"] ?? int.MaxValue;
                var records = Enumerable.Range(1, count).Where(id => id > afterId).Skip(offset).Take(limit).Select(id => new { id });
                return FakeOdooServer.Result(records.ToArray());
            };
            return new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());
        }

        private static async Task<List<long>> ReadIdsAsync(IAsyncEnumerable<TestPartnerOdooModel> records)
        {
            var ids = new List<long>();
            await foreach (var record in records)
                ids.Add(record.Id);
            return ids;
        }

        [Fact]
        public async Task Reads_all_records_page_by_page_by_id()
        {
            var repository = CreateRepository(5);

            var ids = await ReadIdsAsync(repository.Query().Where(x => x.IsCompany).AsAsyncEnumerable(pageSize: 2));

            ids.Should().Equal(1, 2, 3, 4, 5);
            _server.ObjectCalls.Should().HaveCount(3);
            _server.ObjectCalls.Should().OnlyContain(x => (string)x.Kwargs["order"] == "id ASC" && (int)x.Kwargs["limit"] == 2);
            _server.ObjectCalls[2].ModelArgs[0].ToString(Formatting.None).Should().Be("[[\"is_company\",\"=\",true],[\"id\",\">\",4]]");
        }

        [Fact]
        public async Task Full_last_page_needs_one_more_request()
        {
            var repository = CreateRepository(4);

            var ids = await ReadIdsAsync(repository.Query().AsAsyncEnumerable(pageSize: 2));

            ids.Should().Equal(1, 2, 3, 4);
            _server.ObjectCalls.Should().HaveCount(3);
        }

        [Fact]
        public async Task Skip_and_take_are_respected()
        {
            var repository = CreateRepository(10);

            var ids = await ReadIdsAsync(repository.Query().Skip(1).Take(5).AsAsyncEnumerable(pageSize: 2));

            ids.Should().Equal(2, 3, 4, 5, 6);
            _server.ObjectCalls.Select(x => (int)x.Kwargs["limit"]).Should().Equal(2, 2, 1);
        }

        [Fact]
        public async Task Own_order_reads_pages_by_offset()
        {
            var repository = CreateRepository(5);

            var ids = await ReadIdsAsync(repository.Query().OrderBy(x => x.Name).AsAsyncEnumerable(pageSize: 2));

            ids.Should().Equal(1, 2, 3, 4, 5);
            _server.ObjectCalls.Select(x => (int)x.Kwargs["offset"]).Should().Equal(0, 2, 4);
            _server.ObjectCalls.Should().OnlyContain(x => (string)x.Kwargs["order"] == "name ASC");
        }

        [Fact]
        public async Task Builder_is_not_changed()
        {
            var repository = CreateRepository(3);
            var query = repository.Query();

            await ReadIdsAsync(query.AsAsyncEnumerable(pageSize: 1));
            var all = await query.ToListAsync();

            all.Value.Should().HaveCount(3);
            (_server.ObjectCalls.Last().Kwargs?["order"]).Should().BeNull();
        }

        [Fact]
        public async Task Odoo_error_throws_request_exception()
        {
            _server.OnObjectCall = r => FakeOdooServer.Error("odoo.exceptions.AccessError", "no access");
            var repository = new OdooRepository<TestPartnerOdooModel>(_server.CreateClient());

            Func<Task> read = () => ReadIdsAsync(repository.Query().AsAsyncEnumerable());

            (await read.Should().ThrowAsync<OdooRequestException>()).Which.Error.Should().NotBeNull();
        }

        [Fact]
        public async Task Cancellation_stops_reading()
        {
            var repository = CreateRepository(5);
            using var cancellation = new CancellationTokenSource();
            var ids = new List<long>();

            Func<Task> read = async () =>
            {
                await foreach (var record in repository.Query().AsAsyncEnumerable(pageSize: 2).WithCancellation(cancellation.Token))
                {
                    ids.Add(record.Id);
                    cancellation.Cancel();
                }
            };

            await read.Should().ThrowAsync<OperationCanceledException>();
            ids.Should().Equal(1, 2);
        }
    }
}
