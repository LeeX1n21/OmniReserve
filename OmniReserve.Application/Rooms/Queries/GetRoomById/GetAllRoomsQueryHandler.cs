using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<Room>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IDistributedCache _cache;
    private const string CACHE_KEY = "rooms_catalog";

    public GetAllRoomsQueryHandler(IRoomRepository roomRepository, IDistributedCache cache)
    {
        _roomRepository = roomRepository;
        _cache = cache;
    }

