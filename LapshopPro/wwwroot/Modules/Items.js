var AjaxGetHelper = {
    GetAll: function () {
        Helper.AjaxCallGet(
            "https://localhost:7010/api/items",
            {},
            "json",
            function (response) {
                var items = response.data || [];

                // ✅ اعمل pagination هنا (جوه success)
                $('#Itempagination').pagination({
                    dataSource: items,
                    pageSize: 32,
                    showPrevious: true,
                    showNext: true,
                  
                    callback: function (data, pagination) {
                        var HTMLitems = "";
                        for (var i = 0; i < data.length; i++) {
                            HTMLitems += AjaxGetHelper.DrawItems(data[i]);
                        }
                        //console.log(data);
                        //console.log(pagination);  
                        $("#Itemsarea").html(HTMLitems);
                    }
                });
            },
            function () {
                console.error("Error loading items");
            }
        );
    },

    DrawItems: function (item) {
        const img = `/Uploads/Items/${(item.imageName || '').replace(/^\/+/, '')}`;

        const id = item.itemid ?? item.itemId ?? item.Itemid ?? item.ItemID;
        const detailsUrl = `/Items/ItemDetails?Itemid=${id}`;

        return `
      <div class="col-xl-3 col-6 col-grid-box">
        <div class="product-box">
          <div class="img-wrapper">
            <div class="front">
              <a href="${detailsUrl}">
                <img src="${img}" class="img-fluid" alt="${item.itemName}">
              </a>
            </div>
            <div class="back">
              <a href="${detailsUrl}">
                <img src="${img}" class="img-fluid" alt="${item.itemName}">
              </a>
            </div>
          </div>

          <div class="product-detail">
            <a href="${detailsUrl}">
              <h6>${item.itemName}</h6>
            </a>

            <p>${item.description || ''}</p>
            <h4>${item.salesPrice} EGP</h4>
          </div>
        </div>
      </div>`;
    }
};
