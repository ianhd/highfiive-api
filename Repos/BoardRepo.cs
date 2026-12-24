using Api.Models;
using Dapper;

namespace Api.Repos;

public class BoardRepo : _BaseRepo
{
    public BoardRepo(DapperContext context) : base(context) { }

    public async Task Delete(int board_id)
    {
        using var conn = _context.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        await conn.ExecuteAsync("delete from post where board_id = @board_id", new { board_id }, tx);
        await conn.ExecuteAsync("delete from board where board_id = @board_id", new { board_id }, tx);
        tx.Commit();
    }

    public async Task<int> DbPing()
    {
        using var conn = _context.CreateConnection();
        var count = await conn.QueryFirstOrDefaultAsync<int>(@"
            select count(board_id) from board
        ");
        return count;
    }

    public async Task<Board> Get(int board_id)
    {
        using var conn = _context.CreateConnection();
        var board = await conn.QueryFirstOrDefaultAsync<Board>(@"
            select * from board where board_id = @board_id
        ", new { board_id });

        return board;
    }

    public async Task<List<Board>> GetAll(int user_id)
    {
        using var conn = _context.CreateConnection();
        return (await conn.QueryAsync<Board>(@"
            select b.board_id, b.first_name, b.last_name, b.pexels_photo_id, b.title, b.date_created, count(p.board_id) as num_posts
            from board b
                left join post p on p.board_id = b.board_id
            where user_id = @user_id
            group by b.board_id, b.first_name, b.last_name, b.pexels_photo_id, b.title, b.date_created
            order by date_created desc
        ", new { user_id })).ToList();
    }

    public async Task<List<Board>> GetAllAdmin()
    {
        using var conn = _context.CreateConnection();
        return (await conn.QueryAsync<Board>(@"
            select b.board_id, b.first_name, b.last_name, b.pexels_photo_id, b.title, b.date_created, count(p.board_id) as num_posts
            from board b
                left join post p on p.board_id = b.board_id
            group by b.board_id, b.first_name, b.last_name, b.pexels_photo_id, b.title, b.date_created
            order by date_created desc
        ")).ToList();
    }

    public async Task<Board> Insert(Board item)
    {
        using var conn = _context.CreateConnection();

        var sql = @"
insert into board
    (first_name, user_id, last_name, occasion_id, pexels_photo_id, title)
values
    (@first_name, @user_id, @last_name, @occasion_id, @pexels_photo_id, @title)
returning board_id, date_created
        ";

        var row = await conn.QueryFirstOrDefaultAsync<BoardInsertResult>(sql, item);
        if (row is null)
        {
            throw new InvalidOperationException("Insert did not return a board row.");
        }

        item.board_id = row.board_id;
        item.date_created = row.date_created;
        return item;
    }

    private sealed class BoardInsertResult
    {
        public int board_id { get; set; }
        public DateTime date_created { get; set; }
    }
}
