using Application.DTOs.Request.TradeItems;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Trades
{
    public class TradeCreateRequest
    {
        [Required]
        public int ReceiverId { get; set; }

        // Lista de ítems que compondrán el intercambio
        [Required]
        [MinLength(1, ErrorMessage = "Un intercambio debe tener al menos un recurso")]
        public List<TradeItemRequest> Items { get; set; } = new();
    }
}
