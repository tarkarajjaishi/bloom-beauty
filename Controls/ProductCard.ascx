<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ProductCard.ascx.cs" Inherits="BloomBeauty.Controls.ProductCard" %>

<div class="card h-100 shadow-sm product-card">
    <img src='<%# Eval("ImageUrl") %>' class="card-img-top" alt='<%# Eval("Name") %>' style="height:200px; object-fit:cover;"
         onerror="this.src='https://via.placeholder.com/400x200?text=No+Image'" />
    <div class="card-body d-flex flex-column">
        <h5 class="card-title"><%# Eval("Name") %></h5>
        <p class="text-muted small"><%# Eval("Description").ToString().Length > 80 ? Eval("Description").ToString().Substring(0, 80) + "..." : Eval("Description") %></p>
        <div class="mt-auto">
            <span class="h5 text-purple">Rs. <%# Eval("Price", "{0:N2}") %></span>
            <a href='ProductDetails.aspx?id=<%# Eval("Id") %>' class="btn btn-purple btn-sm float-right">View Details</a>
        </div>
    </div>
</div>
